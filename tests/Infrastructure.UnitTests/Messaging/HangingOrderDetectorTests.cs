using System.Collections.Concurrent;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;
using PinPredict.Oms.Infrastructure.Messaging;

namespace PinPredict.Oms.Infrastructure.UnitTests.Messaging;

public sealed class HangingOrderDetectorTests
{
    [Fact]
    public async Task StagedOrderOlderThanThresholdSendsOrderStatusRequest()
    {
        var utcNow = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc);
        var requests = new ConcurrentQueue<OrderStatusRequest>();
        var detector = CreateDetector(
            utcNow,
            requests);
        var order = CreateOrder(OrderStatus.Staged, utcNow.AddSeconds(-4));

        await detector.EnqueueSendOrder(order, CancellationToken.None);
        await detector.StartAsync(CancellationToken.None);

        try
        {
            await WaitForRequestCountAsync(requests, 1);

            Assert.True(requests.TryPeek(out var request));
            Assert.Equal(order.ClOrdId, request.ClOrdId);
            Assert.Equal(order.ExchangeOrderSide, request.OrderSideId);
        }
        finally
        {
            await detector.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task AcknowledgedExecutionReportRemovesTrackedOrder()
    {
        var utcNow = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc);
        var requests = new ConcurrentQueue<OrderStatusRequest>();
        var detector = CreateDetector(
            utcNow,
            requests);
        var order = CreateOrder(OrderStatus.Staged, utcNow.AddSeconds(-4));
        var executionReport = CreateExecutionReport(order, OrderStatus.New);

        await detector.EnqueueSendOrder(order, CancellationToken.None);
        await detector.EnqueueExecutionReport(executionReport, CancellationToken.None);
        await detector.StartAsync(CancellationToken.None);

        try
        {
            await Task.Delay(TimeSpan.FromMilliseconds(100), CancellationToken.None);

            Assert.Empty(requests);
        }
        finally
        {
            await detector.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task NonStagedOrderIsIgnored()
    {
        var utcNow = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc);
        var requests = new ConcurrentQueue<OrderStatusRequest>();
        var detector = CreateDetector(
            utcNow,
            requests);
        var order = CreateOrder(OrderStatus.New, utcNow.AddSeconds(-4));

        await detector.EnqueueSendOrder(order, CancellationToken.None);
        await detector.StartAsync(CancellationToken.None);

        try
        {
            await Task.Delay(TimeSpan.FromMilliseconds(100), CancellationToken.None);

            Assert.Empty(requests);
        }
        finally
        {
            await detector.StopAsync(CancellationToken.None);
        }
    }

    private static HangingOrderDetector CreateDetector(
        DateTime utcNow,
        ConcurrentQueue<OrderStatusRequest> requests)
    {
        return new HangingOrderDetector(
            TimeSpan.FromMilliseconds(10),
            TimeSpan.FromSeconds(3),
            () => utcNow,
            (request, cancellationToken) =>
            {
                requests.Enqueue(request);

                return Task.CompletedTask;
            });
    }

    private static Order CreateOrder(
        OrderStatus orderStatus,
        DateTime createDateUtc)
    {
        return new Order(
            1,
            orderStatus,
            Guid.NewGuid(),
            10,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            25,
            20,
            createDateUtc,
            createDateUtc);
    }

    private static ExecutionReport CreateExecutionReport(
        Order order,
        OrderStatus orderStatus)
    {
        return new ExecutionReport(
            Guid.NewGuid().ToString(),
            order.ClOrdId,
            (short)order.ExchangeOrderSide,
            new DollarValue(0m),
            0m,
            (short)orderStatus);
    }

    private static async Task WaitForRequestCountAsync(
        ConcurrentQueue<OrderStatusRequest> requests,
        int expectedRequestCount)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(3);

        while (requests.Count < expectedRequestCount && DateTimeOffset.UtcNow < deadline)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(10), CancellationToken.None);
        }

        Assert.True(
            requests.Count >= expectedRequestCount,
            $"Expected {expectedRequestCount} order status request(s).");
    }
}
