using PinPredict.Oms.Domain.Orders;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.OrderFills;

public sealed class PartialFillTests(ITestOutputHelper output)
    : OrderFillScenarioTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangePartialFillUpdatesOrderToPartiallyFilled()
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

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.PartiallyFilled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.PartiallyFilled,
            partialFillQty,
            [partialFillQty]);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangeDuplicatePartialFillAppliesFillOnce()
    {
        const decimal partialFillQty = 4m;

        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            var executionReport = CreateExecutionReport(
                stagedOrder,
                OrderStatus.PartiallyFilled,
                partialFillQty,
                order.OrderPx.Value);

            return WithAcknowledgedExecutionReport(
                stagedOrder,
                executionReport,
                executionReport);
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.PartiallyFilled);

        AssertOrderFillState(
            order,
            stagedOrder.OrderId,
            OrderStatus.PartiallyFilled,
            partialFillQty,
            [partialFillQty]);
    }
}
