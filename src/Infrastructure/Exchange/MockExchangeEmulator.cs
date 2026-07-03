using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Infrastructure.Exchange;

public sealed class MockExchangeEmulator : IExchangeEmulator
{
    private const string CancelRejectReason = "Mock exchange rejected cancel request.";
    private static readonly DollarValue ZeroFillPx = new(0m);
    private readonly IKafkaProducer kafkaProducer;
    private readonly Random random;

    public MockExchangeEmulator(IKafkaProducer kafkaProducer)
        : this(kafkaProducer, Random.Shared)
    {
    }

    internal MockExchangeEmulator(IKafkaProducer kafkaProducer, Random random)
    {
        this.kafkaProducer = kafkaProducer;
        this.random = random;
    }

    public async Task SendOrder(
        SendOrderRequest request,
        CancellationToken cancellationToken)
    {
        ValidateSendOrder(request);

        await PublishReportAsync(request, 0m, OrderStatus.New, cancellationToken);

        var outcome = SelectOutcome(request.OrderQty);

        switch (outcome)
        {
            case MockOrderExecutionOutcome.Canceled:
                await PublishReportAsync(request, 0m, OrderStatus.Canceled, cancellationToken);
                break;
            case MockOrderExecutionOutcome.Rejected:
                await PublishReportAsync(request, 0m, OrderStatus.Rejected, cancellationToken);
                break;
            case MockOrderExecutionOutcome.Filled:
                await PublishFilledReportsAsync(request, request.OrderQty, cancellationToken);
                break;
            case MockOrderExecutionOutcome.PartiallyFilledCanceled:
                await PublishPartiallyFilledCanceledReportsAsync(request, cancellationToken);
                break;
            case MockOrderExecutionOutcome.PartiallyFilledFilled:
                await PublishPartiallyFilledFilledReportsAsync(request, cancellationToken);
                break;
            default:
                throw new InvalidOperationException("Unsupported mock order execution outcome.");
        }
    }

    public async Task SendOrderCancel(
        SendOrderCancelRequest request,
        CancellationToken cancellationToken)
    {
        ValidateSendOrderCancel(request);

        var cancelOutcome = random.Next(0, 2);
        if (cancelOutcome == 1)
        {
            await kafkaProducer.SendCancelReject(
                new CancelReject(
                    request.ClOrdId,
                    CancelRejectReason));

            return;
        }

        var executionReport = new ExecutionReport(
            CreateExecutionReportId(),
            request.ClOrdId,
            (short)request.OrderSideId,
            ZeroFillPx,
            0m,
            (short)OrderStatus.Canceled);

        await kafkaProducer.SendExecutionReport(executionReport);
    }

    public async Task SendOrderStatusRequest(
        OrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        ValidateOrderStatusRequest(request);

        var executionReport = new ExecutionReport(
            CreateExecutionReportId(),
            request.ClOrdId,
            (short)request.OrderSideId,
            ZeroFillPx,
            0m,
            (short)OrderStatus.New);

        await kafkaProducer.SendExecutionReport(executionReport);
    }

    private MockOrderExecutionOutcome SelectOutcome(int orderQty)
    {
        var outcomeCount = orderQty > 1
            ? 5
            : 3;

        return (MockOrderExecutionOutcome)random.Next(0, outcomeCount);
    }

    private async Task PublishPartiallyFilledCanceledReportsAsync(
        SendOrderRequest request,
        CancellationToken cancellationToken)
    {
        var partialFillQty = random.Next(1, request.OrderQty);

        await PublishFilledReportsAsync(
            request,
            partialFillQty,
            OrderStatus.PartiallyFilled,
            cancellationToken);

        await PublishReportAsync(request, 0m, OrderStatus.Canceled, cancellationToken);
    }

    private async Task PublishPartiallyFilledFilledReportsAsync(
        SendOrderRequest request,
        CancellationToken cancellationToken)
    {
        var partialFillQty = random.Next(1, request.OrderQty);

        await PublishFilledReportsAsync(
            request,
            partialFillQty,
            OrderStatus.PartiallyFilled,
            cancellationToken);

        await PublishReportAsync(
            request,
            request.OrderQty - partialFillQty,
            OrderStatus.Filled,
            cancellationToken);
    }

    private async Task PublishFilledReportsAsync(
        SendOrderRequest request,
        int fillQty,
        CancellationToken cancellationToken)
    {
        var remainingQty = fillQty;

        while (remainingQty > 0)
        {
            var reportFillQty = NextFillQuantity(remainingQty);
            remainingQty -= reportFillQty;

            var orderStatus = remainingQty == 0
                ? OrderStatus.Filled
                : OrderStatus.PartiallyFilled;

            await PublishReportAsync(request, reportFillQty, orderStatus, cancellationToken);
        }
    }

    private async Task PublishFilledReportsAsync(
        SendOrderRequest request,
        int fillQty,
        OrderStatus orderStatus,
        CancellationToken cancellationToken)
    {
        var remainingQty = fillQty;

        while (remainingQty > 0)
        {
            var reportFillQty = NextFillQuantity(remainingQty);
            remainingQty -= reportFillQty;

            await PublishReportAsync(request, reportFillQty, orderStatus, cancellationToken);
        }
    }

    private int NextFillQuantity(int remainingQty)
    {
        if (remainingQty == 1)
        {
            return 1;
        }

        return random.Next(1, remainingQty + 1);
    }

    private async Task PublishReportAsync(
        SendOrderRequest request,
        decimal fillQty,
        OrderStatus orderStatus,
        CancellationToken cancellationToken)
    {
        var executionReport = new ExecutionReport(
            CreateExecutionReportId(),
            request.ClOrdId,
            (short)request.OrderSideId,
            fillQty == 0m ? ZeroFillPx : request.OrderPx,
            fillQty,
            (short)orderStatus);

        await kafkaProducer.SendExecutionReport(executionReport);
    }

    private static string CreateExecutionReportId()
    {
        return Guid.NewGuid().ToString();
    }

    private static void ValidateSendOrder(SendOrderRequest request)
    {
        if (request.ClOrdId == Guid.Empty)
        {
            throw new ArgumentException("Client order id is required.", nameof(request));
        }

        ValidateOrderSide(request.OrderSideId, nameof(request));

        if (request.OrderQty <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Order quantity must be positive.");
        }
    }

    private static void ValidateSendOrderCancel(SendOrderCancelRequest request)
    {
        if (request.ClOrdId == Guid.Empty)
        {
            throw new ArgumentException("Client order id is required.", nameof(request));
        }

        ValidateOrderSide(request.OrderSideId, nameof(request));
    }

    private static void ValidateOrderStatusRequest(OrderStatusRequest request)
    {
        if (request.ClOrdId == Guid.Empty)
        {
            throw new ArgumentException("Client order id is required.", nameof(request));
        }

        ValidateOrderSide(request.OrderSideId, nameof(request));
    }

    private static void ValidateOrderSide(ExchangeOrderSide orderSideId, string parameterName)
    {
        if (orderSideId is not ExchangeOrderSide.Buy and not ExchangeOrderSide.Sell)
        {
            throw new ArgumentOutOfRangeException(parameterName, "Order side must be buy or sell.");
        }
    }
}
