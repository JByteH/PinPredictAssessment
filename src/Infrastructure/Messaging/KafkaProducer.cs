using MediatR;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.Messaging;

public sealed class KafkaProducer : IKafkaProducer
{
    private readonly Func<IExchangeEmulator> exchangeEmulatorFactory;
    private readonly IExecutionReportConsumer executionReportConsumer;
    private readonly IHangingOrderDetector hangingOrderDetector;
    private readonly ISender sender;

    public KafkaProducer(
        IExchangeEmulator exchangeEmulator,
        ISender sender,
        IExecutionReportConsumer executionReportConsumer)
        : this(
            () => exchangeEmulator,
            sender,
            executionReportConsumer,
            NoopHangingOrderDetector.Instance)
    {
    }

    internal KafkaProducer(
        Func<IExchangeEmulator> exchangeEmulatorFactory,
        ISender sender,
        IExecutionReportConsumer executionReportConsumer,
        IHangingOrderDetector hangingOrderDetector)
    {
        ArgumentNullException.ThrowIfNull(exchangeEmulatorFactory);
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(executionReportConsumer);
        ArgumentNullException.ThrowIfNull(hangingOrderDetector);

        this.exchangeEmulatorFactory = exchangeEmulatorFactory;
        this.sender = sender;
        this.executionReportConsumer = executionReportConsumer;
        this.hangingOrderDetector = hangingOrderDetector;
    }

    public async Task SendOrderIntent(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        await hangingOrderDetector.EnqueueSendOrder(order, CancellationToken.None);

        var exchangeEmulator = exchangeEmulatorFactory();
        var request = new SendOrderRequest(
            order.ClOrdId,
            order.ExchangeOrderSide,
            order.StrategyPrice,
            order.OrderQty);

        await exchangeEmulator.SendOrder(request, CancellationToken.None);
    }

    public async Task SendOrderCancel(SendOrderCancelRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var exchangeEmulator = exchangeEmulatorFactory();

        await exchangeEmulator.SendOrderCancel(request, CancellationToken.None);
    }

    public async Task SendOrderStatusRequest(OrderStatusRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var exchangeEmulator = exchangeEmulatorFactory();

        await exchangeEmulator.SendOrderStatusRequest(request, CancellationToken.None);
    }

    public async Task SendExecutionReport(ExecutionReport executionReport)
    {
        ArgumentNullException.ThrowIfNull(executionReport);

        await hangingOrderDetector.EnqueueExecutionReport(
            executionReport,
            CancellationToken.None);

        await executionReportConsumer.EnqueueExecutionReport(
            executionReport,
            CancellationToken.None);
    }

    public async Task SendCancelReject(CancelReject cancelReject)
    {
        ArgumentNullException.ThrowIfNull(cancelReject);

        await sender.Send(
            new CancelRejectCommand(cancelReject),
            CancellationToken.None);
    }
}
