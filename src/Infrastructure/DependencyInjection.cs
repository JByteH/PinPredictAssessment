using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MediatR;
using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Infrastructure.Exchange;
using PinPredict.Oms.Infrastructure.Messaging;
using PinPredict.Oms.Infrastructure.Persistence;

namespace PinPredict.Oms.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.ConnectionString),
                "Database connection string is required.");

        services.AddSingleton<IOrderStore, MySQLOrderStore>();
        services.AddSingleton<ExecutionReportConsumer>();
        services.AddSingleton<IExecutionReportConsumer>(
            serviceProvider => serviceProvider.GetRequiredService<ExecutionReportConsumer>());
        services.AddHostedService(
            serviceProvider => serviceProvider.GetRequiredService<ExecutionReportConsumer>());
        services.AddSingleton<HangingOrderDetector>();
        services.AddSingleton<IHangingOrderDetector>(
            serviceProvider => serviceProvider.GetRequiredService<HangingOrderDetector>());
        services.AddHostedService(
            serviceProvider => serviceProvider.GetRequiredService<HangingOrderDetector>());
        services.TryAddScoped<IExchangeEmulator, MockExchangeEmulator>();
        services.TryAddScoped<IKafkaProducer>(
            serviceProvider => new KafkaProducer(
                () => serviceProvider.GetRequiredService<IExchangeEmulator>(),
                serviceProvider.GetRequiredService<ISender>(),
                serviceProvider.GetRequiredService<IExecutionReportConsumer>(),
                serviceProvider.GetRequiredService<IHangingOrderDetector>()));

        return services;
    }
}
