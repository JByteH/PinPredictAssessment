using PinPredict.Oms.Domain.Orders;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.OrderFills;

public sealed class FullyFilledTests(ITestOutputHelper output)
    : OrderFillScenarioTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangeFillUpdatesOrderToFilled()
    {
        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            Assert.Equal(stagedOrder.ClOrdId, order.ClOrdId);
            Assert.Equal(stagedOrder.ExchangeOrderSide, order.OrderSideId);
            Assert.Equal(OrderQty, order.OrderQty);

            return WithAcknowledgedExecutionReport(
                stagedOrder,
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.Filled,
                    OrderQty,
                    order.OrderPx.Value));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Filled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.Filled,
            OrderQty,
            [OrderQty]);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangeDuplicateFillAppliesFillOnce()
    {
        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            var executionReport = CreateExecutionReport(
                stagedOrder,
                OrderStatus.Filled,
                OrderQty,
                order.OrderPx.Value);

            return WithAcknowledgedExecutionReport(
                stagedOrder,
                executionReport,
                executionReport);
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Filled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.Filled,
            OrderQty,
            [OrderQty]);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangeCancelAfterFillLeavesOrderFilled()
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
                    order.OrderPx.Value),
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.Canceled,
                    0m,
                    0m));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Filled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.Filled,
            OrderQty,
            [OrderQty]);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangePartialFillThenFillUpdatesOrderToFilled()
    {
        const decimal partialFillQty = 4m;
        const decimal finalFillQty = OrderQty - partialFillQty;

        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            return WithAcknowledgedExecutionReport(
                stagedOrder,
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.PartiallyFilled,
                    partialFillQty,
                    order.OrderPx.Value),
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.Filled,
                    finalFillQty,
                    order.OrderPx.Value));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Filled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.Filled,
            OrderQty,
            [partialFillQty, finalFillQty]);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangePartialFillThenPartialFillThenFillUpdatesOrderToFilled()
    {
        const decimal firstPartialFillQty = 3m;
        const decimal secondPartialFillQty = 2m;
        const decimal finalFillQty = OrderQty - firstPartialFillQty - secondPartialFillQty;

        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            return WithAcknowledgedExecutionReport(
                stagedOrder,
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.PartiallyFilled,
                    firstPartialFillQty,
                    order.OrderPx.Value),
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.PartiallyFilled,
                    secondPartialFillQty,
                    order.OrderPx.Value),
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.Filled,
                    finalFillQty,
                    order.OrderPx.Value));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Filled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.Filled,
            OrderQty,
            [firstPartialFillQty, secondPartialFillQty, finalFillQty]);
    }
}
