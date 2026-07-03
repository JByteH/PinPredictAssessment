using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Application.Queries;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;
using Xunit.Abstractions;
using DomainOrder = PinPredict.Oms.Domain.Orders.Order;

namespace PinPredict.Oms.ServiceTests.Messaging;

public sealed class HangingOrderDetectorServiceTests(ITestOutputHelper output)
    : ServiceTestBase(output)
{
    private const int OrderQty = 10;
    private const decimal OrderPrice = 0.4500m;

    [Fact]
    [Trait("Category", "Service")]
    public async Task HangingOrderPublishesStatusRequestAndProcessesNewStatusReport()
    {
        var stagedOrder = await StageOrderAsync();
        Exchange.RespondToNextOrderStatusRequestWith(CreateNewExecutionReport);

        await KafkaProducer.SendOrderIntent(CreateHangingOrder(stagedOrder));

        var statusRequest = await WaitForOrderStatusRequestAsync(stagedOrder.ClOrdId);
        Assert.Equal(stagedOrder.ClOrdId, statusRequest.ClOrdId);
        Assert.Equal(stagedOrder.ExchangeOrderSide, statusRequest.OrderSideId);

        var sentOrder = Assert.Single(Exchange.SentOrders);
        Assert.Equal(stagedOrder.ClOrdId, sentOrder.ClOrdId);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.New);

        Assert.Equal(OrderStatus.New, order.OrderStatus);
        Assert.Equal(0m, order.TotalFillQty);
    }

    private async Task<OrderIntentResponse> StageOrderAsync()
    {
        var result = await Sender.Send(
            new OrderIntentCommand(
                DateTimeOffset.UtcNow.UtcTicks,
                StrategyOrderSide.Buy,
                ExchangeOrderSide.Unknown,
                OrderPrice,
                7),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));

        return result.Value;
    }

    private static DomainOrder CreateHangingOrder(OrderIntentResponse stagedOrder)
    {
        var createDateUtc = DateTime.UtcNow.AddSeconds(-4);

        return new DomainOrder(
            stagedOrder.OrderId,
            stagedOrder.OrderStatus,
            stagedOrder.ClOrdId,
            stagedOrder.OrderIntentId,
            stagedOrder.StrategyOrderSide,
            stagedOrder.ExchangeOrderSide,
            new DollarValue(stagedOrder.StrategyPrice),
            OrderQty,
            stagedOrder.StrategyId,
            createDateUtc,
            createDateUtc);
    }

    private static ExecutionReport CreateNewExecutionReport(OrderStatusRequest request)
    {
        return new ExecutionReport(
            Guid.NewGuid().ToString(),
            request.ClOrdId,
            (short)request.OrderSideId,
            new DollarValue(0m),
            0m,
            (short)OrderStatus.New);
    }

    private async Task<OrderStatusRequest> WaitForOrderStatusRequestAsync(Guid clOrdId)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(6);

        while (DateTimeOffset.UtcNow < deadline)
        {
            ThrowIfHostedServiceFailed();

            var statusRequest = Exchange.SentOrderStatusRequests
                .FirstOrDefault(request => request.ClOrdId == clOrdId);
            if (statusRequest is not null)
            {
                return statusRequest;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(50), CancellationToken.None);
        }

        ThrowIfHostedServiceFailed();

        Assert.Fail("Expected the hanging order detector to publish an order status request.");
        throw new InvalidOperationException("Unreachable after Assert.Fail.");
    }
}
