using ErrorOr;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.UnitTests.Commands;

public sealed class OrderIntentCommandHandlerTests
{
    [Fact]
    public async Task HandleStagesValidOrderIntent()
    {
        var store = new FakeOrderStore(42);
        var handler = new OrderIntentCommandHandler(store);
        var command = new OrderIntentCommand(
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Unknown,
            0.4500m,
            7);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(42, result.Value.OrderId);
        Assert.Equal(1001, result.Value.OrderIntentId);
        Assert.NotEqual(Guid.Empty, result.Value.ClOrdId);
        Assert.Equal(ExchangeOrderSide.Buy, result.Value.ExchangeOrderSide);
        Assert.Equal(OrderStatus.Staged, result.Value.OrderStatus);

        Assert.Equal(1, store.StageCallCount);
        Assert.Equal(result.Value.ClOrdId, store.LastStageOrderRequest.ClOrdId);
        Assert.Equal(1001, store.LastStageOrderRequest.OrderIntentId);
        Assert.Equal(OrderStatus.Staged, store.LastStageOrderRequest.OrderStatus);
    }

    [Fact]
    public async Task HandleReturnsStoreErrorWhenStageOrderFails()
    {
        var error = Error.Failure(
            code: "OrderStore.StageOrderFailed",
            description: "Unable to stage order.");
        var store = new FakeOrderStore(error);
        var handler = new OrderIntentCommandHandler(store);
        var command = new OrderIntentCommand(
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Unknown,
            0.4500m,
            7);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(error.Code, result.FirstError.Code);
        Assert.Equal(1, store.StageCallCount);
    }
}
