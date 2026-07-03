using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Domain.Orders;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.OrderCancels;

public sealed class OrderCancelStatusTests(ITestOutputHelper output)
    : OrderCancelScenarioTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task CancelAlreadyFilledOrderReturnsConflictAndDoesNotSendCancelRequest()
    {
        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            return WithAcknowledgedExecutionReport(
                stagedOrder,
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.Filled,
                    OrderQty,
                    order.OrderPx.Value));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var filledOrder = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Filled);

        AssertOrderFillState(
            filledOrder,
            stagedOrder.OrderId,
            OrderStatus.Filled,
            OrderQty,
            [OrderQty]);

        var result = await Sender.Send(
            new OrderCancelCommand(stagedOrder.OrderId),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("OrderCancel.TerminalOrderStatus", result.FirstError.Code);
        Assert.Empty(Exchange.SentOrderCancels);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task CancelPartiallyFilledOrderSendsCancelRequestAndRetainsPartialFill()
    {
        const decimal partialFillQty = 4m;

        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            return WithAcknowledgedExecutionReport(
                stagedOrder,
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.PartiallyFilled,
                    partialFillQty,
                    order.OrderPx.Value));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var partiallyFilledOrder = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.PartiallyFilled);

        AssertOrderFillState(
            partiallyFilledOrder,
            stagedOrder.OrderId,
            OrderStatus.PartiallyFilled,
            partialFillQty,
            [partialFillQty]);

        Exchange.RespondToNextOrderCancelWith(cancelRequest =>
            CreateExecutionReport(
                stagedOrder,
                OrderStatus.Canceled,
                0m,
                0m));

        var result = await Sender.Send(
            new OrderCancelCommand(stagedOrder.OrderId),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));
        Assert.Equal(stagedOrder.OrderId, result.Value.OrderId);
        Assert.Equal(stagedOrder.ClOrdId, result.Value.ClOrdId);
        Assert.Equal(OrderStatus.PartiallyFilled, result.Value.OrderStatus);

        var cancelRequest = Assert.Single(Exchange.SentOrderCancels);
        Assert.Equal(stagedOrder.ClOrdId, cancelRequest.ClOrdId);
        Assert.Equal(stagedOrder.ExchangeOrderSide, cancelRequest.OrderSideId);

        var canceledOrder = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Canceled);

        AssertOrderFillState(
            canceledOrder,
            stagedOrder.OrderId,
            OrderStatus.Canceled,
            partialFillQty,
            [partialFillQty]);
    }
}
