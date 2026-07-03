using PinPredict.Oms.Domain.Orders;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.OrderFills;

public sealed class RejectedTests(ITestOutputHelper output)
    : OrderFillScenarioTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task ExchangeRejectUpdatesOrderToRejectedWithoutFill()
    {
        var stagedOrder = await StageOrderAsync();

        Exchange.ResponseWith(order =>
        {
            Assert.Equal(stagedOrder.ClOrdId, order.ClOrdId);

            return WithAcknowledgedExecutionReport(
                stagedOrder,
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.Rejected,
                    0m,
                    0m));
        });

        await SendStagedOrderToExchangeAsync(stagedOrder);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Rejected);

        Assert.Equal(OrderStatus.Rejected, order.OrderStatus);
        Assert.Equal(0m, order.TotalFillQty);
        Assert.Equal(0m, order.TotalFillPrice);
        Assert.Empty(order.Fills);
    }
}
