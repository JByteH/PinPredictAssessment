using PinPredict.Oms.Domain.Orders;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.OrderFills;

public sealed class CanceledTests(ITestOutputHelper output)
    : OrderFillScenarioTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangePartialFillThenCancelUpdatesOrderToCanceledAndRetainsFill()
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
            OrderStatus.Canceled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.Canceled,
            partialFillQty,
            [partialFillQty]);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangePartialFillThenPartialFillThenCancelUpdatesOrderToCanceledAndRetainsFills()
    {
        const decimal firstPartialFillQty = 3m;
        const decimal secondPartialFillQty = 2m;
        const decimal totalFillQty = firstPartialFillQty + secondPartialFillQty;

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
                    OrderStatus.Canceled,
                    0m,
                    0m));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Canceled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.Canceled,
            totalFillQty,
            [firstPartialFillQty, secondPartialFillQty]);
    }
}
