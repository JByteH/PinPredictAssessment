using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.OrderCancels;

public abstract class OrderCancelScenarioTestBase(ITestOutputHelper output)
    : ServiceTestBase(output)
{
    protected const int OrderQty = 10;
    protected const decimal OrderPrice = 0.4500m;

    private static long nextOrderIntentId = DateTimeOffset.UtcNow.UtcTicks;

    protected async Task<OrderIntentResponse> StageOrderAsync()
    {
        var result = await Sender.Send(
            new OrderIntentCommand(
                Interlocked.Increment(ref nextOrderIntentId),
                StrategyOrderSide.Buy,
                ExchangeOrderSide.Unknown,
                OrderPrice,
                7),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));

        return result.Value;
    }

    protected async Task SendStagedOrderToExchangeAsync(OrderIntentResponse stagedOrder)
    {
        await Exchange.SendOrder(
            new SendOrderRequest(
                stagedOrder.ClOrdId,
                stagedOrder.ExchangeOrderSide,
                new DollarValue(stagedOrder.StrategyPrice),
                OrderQty),
            CancellationToken.None);
    }

    protected static ExecutionReport CreateExecutionReport(
        OrderIntentResponse stagedOrder,
        OrderStatus orderStatus,
        decimal fillQty,
        decimal fillPx)
    {
        return new ExecutionReport(
            Guid.NewGuid().ToString(),
            stagedOrder.ClOrdId,
            (short)stagedOrder.ExchangeOrderSide,
            new DollarValue(fillPx),
            fillQty,
            (short)orderStatus);
    }

    protected static ExecutionReport CreateAcknowledgedExecutionReport(OrderIntentResponse stagedOrder)
    {
        return CreateExecutionReport(
            stagedOrder,
            OrderStatus.New,
            0m,
            0m);
    }

    protected static IReadOnlyCollection<ExecutionReport> WithAcknowledgedExecutionReport(
        OrderIntentResponse stagedOrder,
        params ExecutionReport[] executionReports)
    {
        var reports = new List<ExecutionReport>
        {
            CreateAcknowledgedExecutionReport(stagedOrder)
        };
        reports.AddRange(executionReports);

        return reports;
    }

    protected static void AssertOrderFillState(
        PinPredict.Oms.Application.Queries.Order order,
        long expectedOrderId,
        OrderStatus expectedOrderStatus,
        decimal expectedTotalFillQty,
        IReadOnlyList<decimal> expectedFillQtys)
    {
        Assert.Equal(expectedOrderId, order.OrderId);
        Assert.Equal(expectedOrderStatus, order.OrderStatus);
        Assert.Equal(expectedTotalFillQty, order.TotalFillQty);
        Assert.Equal(expectedTotalFillQty * OrderPrice, order.TotalFillPrice);
        Assert.Equal(expectedFillQtys.Count, order.Fills.Count);

        for (var index = 0; index < expectedFillQtys.Count; index++)
        {
            Assert.Equal(expectedFillQtys[index], order.Fills[index].FillQty);
            Assert.Equal(OrderPrice, order.Fills[index].FillPx);
        }
    }
}
