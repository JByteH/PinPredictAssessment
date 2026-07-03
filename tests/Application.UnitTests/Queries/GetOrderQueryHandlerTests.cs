using ErrorOr;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Application.Queries;
using PinPredict.Oms.Domain.Orders;
using QueryOrder = PinPredict.Oms.Application.Queries.Order;

namespace PinPredict.Oms.Application.UnitTests.Queries;

public sealed class GetOrderQueryHandlerTests
{
    [Fact]
    public async Task HandleReturnsOrderFromStore()
    {
        var order = CreateOrder();
        var store = new FakeOrderStore(order);
        var handler = new GetOrderQueryHandler(store);

        var result = await handler.Handle(new GetOrderQuery(42), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(42, result.Value.OrderId);
        Assert.Equal(2.0000m, result.Value.TotalFillQty);
        Assert.Equal(0.9000m, result.Value.TotalFillPrice);
        Assert.Single(result.Value.Fills);
        Assert.Equal("exec-1", result.Value.Fills[0].ExecutionReportId);
        Assert.Equal(1, store.GetOrderCallCount);
        Assert.Equal(42, store.LastOrderId);
    }

    [Fact]
    public async Task HandleRejectsNonPositiveOrderId()
    {
        var store = new FakeOrderStore(CreateOrder());
        var handler = new GetOrderQueryHandler(store);

        var result = await handler.Handle(new GetOrderQuery(0), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(Errors.OrderIdRequired.Code, result.FirstError.Code);
        Assert.Equal(0, store.GetOrderCallCount);
    }

    [Fact]
    public async Task HandleReturnsStoreErrorWhenOrderCannotBeLoaded()
    {
        var error = Error.NotFound(
            code: "OrderStore.OrderNotFound",
            description: "Order was not found.");
        var store = new FakeOrderStore(error);
        var handler = new GetOrderQueryHandler(store);

        var result = await handler.Handle(new GetOrderQuery(42), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(error.Code, result.FirstError.Code);
        Assert.Equal(1, store.GetOrderCallCount);
    }

    private static QueryOrder CreateOrder()
    {
        return new QueryOrder(
            42,
            OrderStatus.PartiallyFilled,
            Guid.NewGuid(),
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7,
            new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 1, 12, 1, 0, DateTimeKind.Utc),
            2.0000m,
            0.9000m,
            new List<Fill>
            {
                new(0.4500m, 2.0000m, "exec-1")
            });
    }
}
