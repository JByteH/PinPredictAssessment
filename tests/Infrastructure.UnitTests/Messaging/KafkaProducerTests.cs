using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;
using PinPredict.Oms.Infrastructure.Messaging;
using PinPredict.Oms.Infrastructure.UnitTests.Fakes;

namespace PinPredict.Oms.Infrastructure.UnitTests.Messaging;

public sealed class KafkaProducerTests
{
    [Fact]
    public async Task SendOrderIntentSendsOrderToExchangeEmulator()
    {
        var exchangeEmulator = new RecordingExchangeEmulator();
        var sender = new RecordingSender();
        var executionReportConsumer = new RecordingExecutionReportConsumer();
        var kafkaProducer = new KafkaProducer(exchangeEmulator, sender, executionReportConsumer);
        var order = CreateOrder();

        await kafkaProducer.SendOrderIntent(order);

        Assert.Equal(1, exchangeEmulator.SendOrderCallCount);
        Assert.NotNull(exchangeEmulator.LastSendOrderRequest);
        Assert.Equal(order.ClOrdId, exchangeEmulator.LastSendOrderRequest.ClOrdId);
        Assert.Equal(order.ExchangeOrderSide, exchangeEmulator.LastSendOrderRequest.OrderSideId);
        Assert.Equal(order.StrategyPrice, exchangeEmulator.LastSendOrderRequest.OrderPx);
        Assert.Equal(order.OrderQty, exchangeEmulator.LastSendOrderRequest.OrderQty);
        Assert.Equal(0, sender.SendCallCount);
        Assert.Equal(0, executionReportConsumer.EnqueueCallCount);
    }

    [Fact]
    public async Task SendOrderIntentQueuesOrderForHangingOrderDetector()
    {
        var exchangeEmulator = new RecordingExchangeEmulator();
        var sender = new RecordingSender();
        var executionReportConsumer = new RecordingExecutionReportConsumer();
        var hangingOrderDetector = new RecordingHangingOrderDetector();
        var kafkaProducer = new KafkaProducer(
            () => exchangeEmulator,
            sender,
            executionReportConsumer,
            hangingOrderDetector);
        var order = CreateOrder();

        await kafkaProducer.SendOrderIntent(order);

        Assert.Equal(1, hangingOrderDetector.EnqueueSendOrderCallCount);
        Assert.Same(order, hangingOrderDetector.LastOrder);
    }

    [Fact]
    public async Task SendExecutionReportQueuesReportForConsumer()
    {
        var sender = new RecordingSender();
        var executionReportConsumer = new RecordingExecutionReportConsumer();
        var kafkaProducer = new KafkaProducer(
            new RecordingExchangeEmulator(),
            sender,
            executionReportConsumer);
        var executionReport = new ExecutionReport(
            Guid.NewGuid().ToString(),
            Guid.NewGuid(),
            (short)ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            10m,
            (short)OrderStatus.Filled);

        await kafkaProducer.SendExecutionReport(executionReport);

        Assert.Equal(0, sender.SendCallCount);
        Assert.Equal(1, executionReportConsumer.EnqueueCallCount);
        Assert.Same(executionReport, executionReportConsumer.LastExecutionReport);
    }

    [Fact]
    public async Task SendExecutionReportQueuesReportForHangingOrderDetector()
    {
        var sender = new RecordingSender();
        var executionReportConsumer = new RecordingExecutionReportConsumer();
        var hangingOrderDetector = new RecordingHangingOrderDetector();
        var kafkaProducer = new KafkaProducer(
            () => new RecordingExchangeEmulator(),
            sender,
            executionReportConsumer,
            hangingOrderDetector);
        var executionReport = new ExecutionReport(
            Guid.NewGuid().ToString(),
            Guid.NewGuid(),
            (short)ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            10m,
            (short)OrderStatus.Filled);

        await kafkaProducer.SendExecutionReport(executionReport);

        Assert.Equal(1, hangingOrderDetector.EnqueueExecutionReportCallCount);
        Assert.Same(executionReport, hangingOrderDetector.LastExecutionReport);
    }

    [Fact]
    public async Task SendOrderCancelSendsCancelRequestToExchangeEmulator()
    {
        var exchangeEmulator = new RecordingExchangeEmulator();
        var sender = new RecordingSender();
        var executionReportConsumer = new RecordingExecutionReportConsumer();
        var kafkaProducer = new KafkaProducer(exchangeEmulator, sender, executionReportConsumer);
        var request = new SendOrderCancelRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);

        await kafkaProducer.SendOrderCancel(request);

        Assert.Equal(1, exchangeEmulator.SendOrderCancelCallCount);
        Assert.Same(request, exchangeEmulator.LastSendOrderCancelRequest);
        Assert.Equal(0, sender.SendCallCount);
        Assert.Equal(0, executionReportConsumer.EnqueueCallCount);
    }

    [Fact]
    public async Task SendOrderStatusRequestSendsStatusRequestToExchangeEmulator()
    {
        var exchangeEmulator = new RecordingExchangeEmulator();
        var sender = new RecordingSender();
        var executionReportConsumer = new RecordingExecutionReportConsumer();
        var kafkaProducer = new KafkaProducer(exchangeEmulator, sender, executionReportConsumer);
        var request = new OrderStatusRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);

        await kafkaProducer.SendOrderStatusRequest(request);

        Assert.Equal(1, exchangeEmulator.SendOrderStatusRequestCallCount);
        Assert.Same(request, exchangeEmulator.LastOrderStatusRequest);
        Assert.Equal(0, sender.SendCallCount);
        Assert.Equal(0, executionReportConsumer.EnqueueCallCount);
    }

    [Fact]
    public async Task SendCancelRejectSendsCancelRejectCommand()
    {
        var sender = new RecordingSender();
        var executionReportConsumer = new RecordingExecutionReportConsumer();
        var kafkaProducer = new KafkaProducer(
            new RecordingExchangeEmulator(),
            sender,
            executionReportConsumer);
        var cancelReject = new CancelReject(Guid.NewGuid(), "Too late to cancel.");

        await kafkaProducer.SendCancelReject(cancelReject);

        Assert.Equal(1, sender.SendCallCount);
        var command = Assert.IsType<CancelRejectCommand>(sender.LastRequest);
        Assert.Same(cancelReject, command.CancelReject);
        Assert.Equal(0, executionReportConsumer.EnqueueCallCount);
    }

    private static Order CreateOrder()
    {
        var now = new DateTime(2026, 7, 1, 11, 0, 0, DateTimeKind.Utc);

        return new Order(
            1,
            OrderStatus.Staged,
            Guid.NewGuid(),
            10,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            25,
            20,
            now,
            now);
    }
}
