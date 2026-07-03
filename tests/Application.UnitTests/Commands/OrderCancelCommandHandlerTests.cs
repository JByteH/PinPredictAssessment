using ErrorOr;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Domain.Orders;
using QueryOrder = PinPredict.Oms.Application.Queries.Order;

namespace PinPredict.Oms.Application.UnitTests.Commands;

public sealed class OrderCancelCommandHandlerTests
{
    [Fact]
    public async Task HandleSendsCancelRequestForExistingNonTerminalOrder()
    {
        var order = CreateOrder(OrderStatus.PartiallyFilled);
        var store = new FakeOrderStore(42)
        {
            GetOrderResult = order
        };
        var kafkaProducer = new FakeKafkaProducer();
        var handler = new OrderCancelCommandHandler(store, kafkaProducer);

        var result = await handler.Handle(
            new OrderCancelCommand(order.OrderId),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(order.OrderId, result.Value.OrderId);
        Assert.Equal(order.ClOrdId, result.Value.ClOrdId);
        Assert.Equal(order.ExchangeOrderSide, result.Value.ExchangeOrderSide);
        Assert.Equal(order.OrderStatus, result.Value.OrderStatus);

        Assert.Equal(1, store.GetOrderCallCount);
        Assert.Equal(order.OrderId, store.LastOrderId);
        var cancelRequest = Assert.Single(kafkaProducer.OrderCancelRequests);
        Assert.Equal(order.ClOrdId, cancelRequest.ClOrdId);
        Assert.Equal(order.ExchangeOrderSide, cancelRequest.OrderSideId);
    }

    [Fact]
    public async Task HandleReturnsNotFoundAndDoesNotSendCancelWhenOrderDoesNotExist()
    {
        var error = Error.NotFound(
            code: "OrderStore.OrderNotFound",
            description: "Order 404 was not found.");
        var store = new FakeOrderStore(42)
        {
            GetOrderResult = error
        };
        var kafkaProducer = new FakeKafkaProducer();
        var handler = new OrderCancelCommandHandler(store, kafkaProducer);

        var result = await handler.Handle(
            new OrderCancelCommand(404),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(error.Code, result.FirstError.Code);
        Assert.Equal(1, store.GetOrderCallCount);
        Assert.Empty(kafkaProducer.OrderCancelRequests);
    }

    [Theory]
    [InlineData(OrderStatus.Filled)]
    [InlineData(OrderStatus.DoneForDay)]
    [InlineData(OrderStatus.Canceled)]
    [InlineData(OrderStatus.Rejected)]
    [InlineData(OrderStatus.Expired)]
    public async Task HandleReturnsConflictAndDoesNotSendCancelForTerminalOrder(OrderStatus orderStatus)
    {
        var order = CreateOrder(orderStatus);
        var store = new FakeOrderStore(42)
        {
            GetOrderResult = order
        };
        var kafkaProducer = new FakeKafkaProducer();
        var handler = new OrderCancelCommandHandler(store, kafkaProducer);

        var result = await handler.Handle(
            new OrderCancelCommand(order.OrderId),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(Errors.TerminalOrderCannotBeCanceled(order.OrderId, orderStatus).Code, result.FirstError.Code);
        Assert.Equal(ErrorType.Conflict, result.FirstError.Type);
        Assert.Empty(kafkaProducer.OrderCancelRequests);
    }

    private static QueryOrder CreateOrder(OrderStatus orderStatus)
    {
        var now = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc);

        return new QueryOrder(
            42,
            orderStatus,
            Guid.NewGuid(),
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7,
            now,
            now,
            0m,
            0m,
            []);
    }
}
