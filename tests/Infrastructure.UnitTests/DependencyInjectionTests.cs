using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MediatR;
using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Infrastructure.Messaging;
using PinPredict.Oms.Infrastructure.Persistence;
using PinPredict.Oms.Infrastructure.UnitTests.Fakes;

namespace PinPredict.Oms.Infrastructure.UnitTests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructureRegistersDatabaseOptionsAndOrderStore()
    {
        const string connectionString = "Server=localhost;Port=3307;Database=Oms;User ID=root;Password=pinpredict;";
        var configuration = new ConfigurationManager
        {
            [$"{DatabaseOptions.SectionName}:{nameof(DatabaseOptions.ConnectionString)}"] = connectionString
        };
        var services = new ServiceCollection();
        services.AddSingleton<ISender>(new RecordingSender());

        services.AddInfrastructure(configuration);

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptionsMonitor<DatabaseOptions>>();
        var orderStore = serviceProvider.GetRequiredService<IOrderStore>();
        var executionReportConsumer = serviceProvider.GetRequiredService<IExecutionReportConsumer>();
        var hangingOrderDetector = serviceProvider.GetRequiredService<IHangingOrderDetector>();
        var hostedServices = serviceProvider.GetServices<IHostedService>().ToArray();

        Assert.Equal(connectionString, options.CurrentValue.ConnectionString);
        Assert.IsType<MySQLOrderStore>(orderStore);
        Assert.IsType<ExecutionReportConsumer>(executionReportConsumer);
        Assert.IsType<HangingOrderDetector>(hangingOrderDetector);
        Assert.Contains(hostedServices, hostedService => ReferenceEquals(executionReportConsumer, hostedService));
        Assert.Contains(hostedServices, hostedService => ReferenceEquals(hangingOrderDetector, hostedService));
    }
}
