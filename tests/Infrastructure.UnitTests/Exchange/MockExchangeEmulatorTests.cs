using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;
using PinPredict.Oms.Infrastructure.Exchange;
using PinPredict.Oms.Infrastructure.UnitTests.Fakes;

namespace PinPredict.Oms.Infrastructure.UnitTests.Exchange;

public sealed class MockExchangeEmulatorTests
{
    [Fact]
    public async Task SendOrderPublishesCanceledReport()
    {
        var kafkaProducer = new RecordingKafkaProducer();
        var emulator = new MockExchangeEmulator(
            kafkaProducer,
            new QueueRandom(0));
        var request = CreateSendOrderRequest(10);

        await emulator.SendOrder(request, CancellationToken.None);

        Assert.Equal(2, kafkaProducer.ExecutionReports.Count);
        var acknowledgedReport = kafkaProducer.ExecutionReports[0];
        var executionReport = kafkaProducer.ExecutionReports[1];
        Assert.Equal(request.ClOrdId, acknowledgedReport.ClOrdId);
        Assert.Equal((short)OrderStatus.New, acknowledgedReport.OrderStatusId);
        Assert.Equal(request.ClOrdId, executionReport.ClOrdId);
        Assert.Equal((short)request.OrderSideId, executionReport.OrderSideId);
        Assert.Equal(0m, executionReport.FillPx.Value);
        Assert.Equal(0m, executionReport.FillQty);
        Assert.Equal((short)OrderStatus.Canceled, executionReport.OrderStatusId);
    }

    [Fact]
    public async Task SendOrderPublishesFullFillReportsUntilOriginalQuantityIsFilled()
    {
        var kafkaProducer = new RecordingKafkaProducer();
        var emulator = new MockExchangeEmulator(
            kafkaProducer,
            new QueueRandom(2, 3, 7));
        var request = CreateSendOrderRequest(10);

        await emulator.SendOrder(request, CancellationToken.None);

        Assert.Equal(3, kafkaProducer.ExecutionReports.Count);
        Assert.Equal((short)OrderStatus.New, kafkaProducer.ExecutionReports[0].OrderStatusId);
        Assert.Equal(10m, kafkaProducer.ExecutionReports.Sum(report => report.FillQty));
        Assert.Equal((short)OrderStatus.PartiallyFilled, kafkaProducer.ExecutionReports[1].OrderStatusId);
        Assert.Equal((short)OrderStatus.Filled, kafkaProducer.ExecutionReports[2].OrderStatusId);
    }

    [Fact]
    public async Task SendOrderPublishesPartialFillsThenCanceledWithoutFillingOriginalQuantity()
    {
        var kafkaProducer = new RecordingKafkaProducer();
        var emulator = new MockExchangeEmulator(
            kafkaProducer,
            new QueueRandom(3, 6, 2, 4));
        var request = CreateSendOrderRequest(10);

        await emulator.SendOrder(request, CancellationToken.None);

        Assert.Equal(4, kafkaProducer.ExecutionReports.Count);
        Assert.Equal((short)OrderStatus.New, kafkaProducer.ExecutionReports[0].OrderStatusId);
        Assert.Equal(6m, kafkaProducer.ExecutionReports.Sum(report => report.FillQty));
        Assert.True(kafkaProducer.ExecutionReports.Sum(report => report.FillQty) < request.OrderQty);
        Assert.All(
            kafkaProducer.ExecutionReports.Skip(1).Take(2),
            report => Assert.Equal((short)OrderStatus.PartiallyFilled, report.OrderStatusId));
        Assert.Equal((short)OrderStatus.Canceled, kafkaProducer.ExecutionReports[3].OrderStatusId);
    }

    [Fact]
    public async Task SendOrderPublishesPartialFillsThenFilledWithOriginalQuantity()
    {
        var kafkaProducer = new RecordingKafkaProducer();
        var emulator = new MockExchangeEmulator(
            kafkaProducer,
            new QueueRandom(4, 6, 2, 4));
        var request = CreateSendOrderRequest(10);

        await emulator.SendOrder(request, CancellationToken.None);

        Assert.Equal(4, kafkaProducer.ExecutionReports.Count);
        Assert.Equal((short)OrderStatus.New, kafkaProducer.ExecutionReports[0].OrderStatusId);
        Assert.Equal(10m, kafkaProducer.ExecutionReports.Sum(report => report.FillQty));
        Assert.All(
            kafkaProducer.ExecutionReports.Skip(1).Take(2),
            report => Assert.Equal((short)OrderStatus.PartiallyFilled, report.OrderStatusId));
        Assert.Equal((short)OrderStatus.Filled, kafkaProducer.ExecutionReports[3].OrderStatusId);
    }

    [Fact]
    public async Task SendOrderCancelPublishesCanceledReport()
    {
        var kafkaProducer = new RecordingKafkaProducer();
        var emulator = new MockExchangeEmulator(
            kafkaProducer,
            new QueueRandom(0));
        var request = new SendOrderCancelRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);

        await emulator.SendOrderCancel(request, CancellationToken.None);

        var executionReport = Assert.Single(kafkaProducer.ExecutionReports);
        Assert.Equal(request.ClOrdId, executionReport.ClOrdId);
        Assert.Equal((short)ExchangeOrderSide.Sell, executionReport.OrderSideId);
        Assert.Equal(0m, executionReport.FillQty);
        Assert.Equal((short)OrderStatus.Canceled, executionReport.OrderStatusId);
    }

    [Fact]
    public async Task SendOrderCancelPublishesCancelReject()
    {
        var kafkaProducer = new RecordingKafkaProducer();
        var emulator = new MockExchangeEmulator(
            kafkaProducer,
            new QueueRandom(1));
        var request = new SendOrderCancelRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);

        await emulator.SendOrderCancel(request, CancellationToken.None);

        Assert.Empty(kafkaProducer.ExecutionReports);
        var cancelReject = Assert.Single(kafkaProducer.CancelRejects);
        Assert.Equal(request.ClOrdId, cancelReject.ClOrdId);
        Assert.Equal("Mock exchange rejected cancel request.", cancelReject.RejectReason);
    }

    [Fact]
    public async Task SendOrderStatusRequestPublishesNewReport()
    {
        var kafkaProducer = new RecordingKafkaProducer();
        var emulator = new MockExchangeEmulator(
            kafkaProducer,
            new QueueRandom(0));
        var request = new OrderStatusRequest(Guid.NewGuid(), ExchangeOrderSide.Sell);

        await emulator.SendOrderStatusRequest(request, CancellationToken.None);

        var executionReport = Assert.Single(kafkaProducer.ExecutionReports);
        Assert.Equal(request.ClOrdId, executionReport.ClOrdId);
        Assert.Equal((short)ExchangeOrderSide.Sell, executionReport.OrderSideId);
        Assert.Equal(0m, executionReport.FillQty);
        Assert.Equal((short)OrderStatus.New, executionReport.OrderStatusId);
    }

    private static SendOrderRequest CreateSendOrderRequest(int orderQty)
    {
        return new SendOrderRequest(
            Guid.NewGuid(),
            ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            orderQty);
    }
}
