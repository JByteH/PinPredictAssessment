using ErrorOr;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PinPredict.Oms.Application;
using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Application.Queries;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Infrastructure;
using PinPredict.Oms.Infrastructure.Messaging;
using PinPredict.Oms.Infrastructure.Persistence;
using PinPredict.Oms.ServiceTests.Fakes;
using Xunit.Abstractions;
using QueryOrder = PinPredict.Oms.Application.Queries.Order;

namespace PinPredict.Oms.ServiceTests;

public abstract class ServiceTestBase : IDisposable
{
    private const string ServiceTestConnectionStringVariableName = "PINPREDICT_OMS_DATABASE_CONNECTION_STRING";
    private const string ConfigurationConnectionStringVariableName = "Database__ConnectionString";
    private const string DefaultLocalConnectionString =
        "Server=localhost;Port=3307;Database=Oms;User ID=root;Password=pinpredict;SslMode=Disabled;";

    private readonly ServiceProvider serviceProvider;
    private readonly IServiceScope serviceScope;
    private readonly IReadOnlyList<IHostedService> hostedServices;

    protected ServiceTestBase(ITestOutputHelper output)
    {
        Output = output;
        ConnectionString = ResolveConnectionString();
        Configuration = CreateConfiguration(ConnectionString);

        var services = new ServiceCollection();
        services.AddApplication();
        services.AddInfrastructure(Configuration);
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        AddScriptedExchangeEmulator(services);
        services.TryAddScoped<IKafkaProducer, KafkaProducer>();
        ConfigureServices(services);

        serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });

        hostedServices = serviceProvider.GetServices<IHostedService>().ToArray();
        foreach (var hostedService in hostedServices)
        {
            hostedService.StartAsync(CancellationToken.None).GetAwaiter().GetResult();
        }

        serviceScope = serviceProvider.CreateScope();
        Sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();
        KafkaProducer = serviceScope.ServiceProvider.GetRequiredService<IKafkaProducer>();
        Exchange.UseKafkaProducer(KafkaProducer);
    }

    protected ITestOutputHelper Output { get; }

    protected IConfiguration Configuration { get; }

    protected string ConnectionString { get; }

    protected ISender Sender { get; }

    protected IKafkaProducer KafkaProducer { get; }

    protected ScriptedExchangeEmulator Exchange { get; } = new();

    public void Dispose()
    {
        foreach (var hostedService in hostedServices.Reverse())
        {
            hostedService.StopAsync(CancellationToken.None).GetAwaiter().GetResult();
        }

        serviceScope.Dispose();
        serviceProvider.Dispose();
        GC.SuppressFinalize(this);
    }

    protected virtual void ConfigureServices(IServiceCollection services)
    {
    }

    protected async Task<QueryOrder> GetOrderAfterProcessingAsync(
        long orderId,
        OrderStatus expectedOrderStatus)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(5);

        while (DateTimeOffset.UtcNow < deadline)
        {
            ThrowIfHostedServiceFailed();

            var result = await Sender.Send(
                new GetOrderQuery(orderId),
                CancellationToken.None);

            Assert.False(result.IsError, FormatErrors(result.Errors));

            if (result.Value.OrderStatus == expectedOrderStatus)
            {
                return result.Value;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(50), CancellationToken.None);
        }

        ThrowIfHostedServiceFailed();

        var finalResult = await Sender.Send(
            new GetOrderQuery(orderId),
            CancellationToken.None);

        Assert.False(finalResult.IsError, FormatErrors(finalResult.Errors));

        return finalResult.Value;
    }

    protected void ThrowIfHostedServiceFailed()
    {
        foreach (var backgroundService in hostedServices.OfType<BackgroundService>())
        {
            if (backgroundService.ExecuteTask?.IsFaulted == true)
            {
                throw backgroundService.ExecuteTask.Exception!;
            }
        }
    }

    private void AddScriptedExchangeEmulator(IServiceCollection services)
    {
        services.RemoveAll<IExchangeEmulator>();
        services.AddSingleton(Exchange);
        services.AddSingleton<IExchangeEmulator>(
            serviceProvider => serviceProvider.GetRequiredService<ScriptedExchangeEmulator>());
    }

    protected static string FormatErrors(IReadOnlyList<Error> errors)
    {
        return string.Join(
            Environment.NewLine,
            errors.Select(error => $"{error.Code}: {error.Description}"));
    }

    private static IConfiguration CreateConfiguration(string connectionString)
    {
        return new ConfigurationManager
        {
            [$"{DatabaseOptions.SectionName}:{nameof(DatabaseOptions.ConnectionString)}"] = connectionString
        };
    }

    private static string ResolveConnectionString()
    {
        var serviceTestConnectionString = Environment.GetEnvironmentVariable(
            ServiceTestConnectionStringVariableName);
        if (!string.IsNullOrWhiteSpace(serviceTestConnectionString))
        {
            return serviceTestConnectionString;
        }

        var configurationConnectionString = Environment.GetEnvironmentVariable(
            ConfigurationConnectionStringVariableName);
        if (!string.IsNullOrWhiteSpace(configurationConnectionString))
        {
            return configurationConnectionString;
        }

        return DefaultLocalConnectionString;
    }
}
