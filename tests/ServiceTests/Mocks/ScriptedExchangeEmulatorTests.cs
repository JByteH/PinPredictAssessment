using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.ServiceTests.Fakes;

public sealed class ScriptedExchangeEmulatorTests
{
    [Fact]
    public async Task SendOrderRecordsRequestAndRunsNextScriptedResponse()
    {
        var exchange = new ScriptedExchangeEmulator();
        var request = CreateSendOrderRequest();
        SendOrderRequest? responseRequest = null;

        exchange.RespondToNextOrderWith(sentOrder =>
        {
            responseRequest = sentOrder;
        });

        await exchange.SendOrder(request, CancellationToken.None);

        Assert.Same(request, responseRequest);
        Assert.Same(request, Assert.Single(exchange.SentOrders));
        Assert.Equal(0, exchange.PendingOrderResponseCount);
    }

    [Fact]
    public async Task SendOrderWithoutScriptedResponseOnlyRecordsRequest()
    {
        var exchange = new ScriptedExchangeEmulator();
        var request = CreateSendOrderRequest();

        await exchange.SendOrder(request, CancellationToken.None);

        Assert.Same(request, Assert.Single(exchange.SentOrders));
        Assert.Equal(0, exchange.PendingOrderResponseCount);
    }

    [Fact]
    public async Task SendOrderCancelRecordsRequestAndRunsNextScriptedResponse()
    {
        var exchange = new ScriptedExchangeEmulator();
        var request = new SendOrderCancelRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);
        SendOrderCancelRequest? responseRequest = null;

        exchange.RespondToNextOrderCancelWith(sentCancel =>
        {
            responseRequest = sentCancel;
        });

        await exchange.SendOrderCancel(request, CancellationToken.None);

        Assert.Same(request, responseRequest);
        Assert.Same(request, Assert.Single(exchange.SentOrderCancels));
        Assert.Equal(0, exchange.PendingCancelResponseCount);
    }

    [Fact]
    public async Task SendOrderStatusRequestRecordsRequestAndRunsNextScriptedResponse()
    {
        var exchange = new ScriptedExchangeEmulator();
        var request = new OrderStatusRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);
        OrderStatusRequest? responseRequest = null;

        exchange.RespondToNextOrderStatusRequestWith(sentStatusRequest =>
        {
            responseRequest = sentStatusRequest;
        });

        await exchange.SendOrderStatusRequest(request, CancellationToken.None);

        Assert.Same(request, responseRequest);
        Assert.Same(request, Assert.Single(exchange.SentOrderStatusRequests));
        Assert.Equal(0, exchange.PendingStatusRequestResponseCount);
    }

    [Fact]
    public async Task ResponseWithExecutionReportPublishesThroughConfiguredKafkaProducer()
    {
        var exchange = new ScriptedExchangeEmulator();
        var kafkaProducer = new RecordingKafkaProducer();
        var request = CreateSendOrderRequest();
        var executionReport = new ExecutionReport(
            Guid.NewGuid().ToString(),
            request.ClOrdId,
            (short)request.OrderSideId,
            request.OrderPx,
            request.OrderQty,
            (short)OrderStatus.Filled);

        exchange.UseKafkaProducer(kafkaProducer);
        exchange.ResponseWith(executionReport);

        await exchange.SendOrder(request, CancellationToken.None);

        Assert.Same(executionReport, Assert.Single(kafkaProducer.ExecutionReports));
        Assert.Same(request, Assert.Single(exchange.SentOrders));
    }

    [Fact]
    public async Task CancelResponseWithCancelRejectPublishesThroughConfiguredKafkaProducer()
    {
        var exchange = new ScriptedExchangeEmulator();
        var kafkaProducer = new RecordingKafkaProducer();
        var request = new SendOrderCancelRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);
        var cancelReject = new CancelReject(request.ClOrdId, "Too late to cancel.");

        exchange.UseKafkaProducer(kafkaProducer);
        exchange.RespondToNextOrderCancelWith(cancelReject);

        await exchange.SendOrderCancel(request, CancellationToken.None);

        Assert.Same(cancelReject, Assert.Single(kafkaProducer.CancelRejects));
        Assert.Same(request, Assert.Single(exchange.SentOrderCancels));
    }

    private static SendOrderRequest CreateSendOrderRequest()
    {
        return new SendOrderRequest(
            Guid.NewGuid(),
            ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            10);
    }
}
