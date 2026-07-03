using ErrorOr;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PinPredict.Oms.Application;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Application.Common.Behaviors;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.UnitTests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public async Task AddApplicationRegistersMediatorHandlersAndPipelineBehaviors()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        var orderStore = new FakeOrderStoreForDependencyInjection(42);
        services.AddSingleton<IOrderStore>(orderStore);

        using var serviceProvider = services.BuildServiceProvider();
        var sender = serviceProvider.GetRequiredService<ISender>();
        var baseBehavior = serviceProvider.GetServices<IPipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>>()
            .Single(pipelineBehavior => pipelineBehavior.GetType().GetGenericTypeDefinition() == typeof(BasePipelineBehavior<,>));
        var validationBehavior = serviceProvider.GetServices<IPipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>>()
            .Single(pipelineBehavior => pipelineBehavior.GetType().GetGenericTypeDefinition() == typeof(ValidationPipelineBehavior<,>));

        var result = await sender.Send(
            new OrderIntentCommand(
                1001,
                StrategyOrderSide.Sell,
                ExchangeOrderSide.Unknown,
                0.5500m,
                7),
            CancellationToken.None);

        Assert.NotNull(baseBehavior);
        Assert.NotNull(validationBehavior);
        Assert.False(result.IsError);
        Assert.Equal(42, result.Value.OrderId);
        Assert.NotEqual(Guid.Empty, result.Value.ClOrdId);
        Assert.Equal(ExchangeOrderSide.Sell, result.Value.ExchangeOrderSide);
        Assert.Equal(1, orderStore.StageCallCount);
    }

    [Fact]
    public async Task AddApplicationRunsValidatorsBeforeHandler()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        var orderStore = new FakeOrderStoreForDependencyInjection(42);
        services.AddSingleton<IOrderStore>(orderStore);

        using var serviceProvider = services.BuildServiceProvider();
        var sender = serviceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(
            new OrderIntentCommand(
                0,
                StrategyOrderSide.Buy,
                ExchangeOrderSide.Unknown,
                0.5500m,
                7),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(Errors.OrderIntentIdRequired.Code, result.FirstError.Code);
        Assert.Equal(0, orderStore.StageCallCount);
    }
}
