using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Application.Queries;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;
using PinPredict.Oms.ServiceTests;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.Commands;

public sealed class OrderCancelCommandServiceTests(ITestOutputHelper output)
    : ServiceTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task SendOrderCancelCommandSendsCancelRequestAndProcessesCanceledReport()
    {
        var stagedOrder = await StageOrderAsync();
        await ProcessAcknowledgedExecutionReportAsync(stagedOrder);

        Exchange.RespondToNextOrderCancelWith(cancelRequest =>
            CreateExecutionReport(
                stagedOrder,
                OrderStatus.Canceled,
                0m,
                0m));

        var result = await Sender.Send(
            new OrderCancelCommand(stagedOrder.OrderId),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));
        Assert.Equal(stagedOrder.OrderId, result.Value.OrderId);
        Assert.Equal(stagedOrder.ClOrdId, result.Value.ClOrdId);

        var cancelRequest = Assert.Single(Exchange.SentOrderCancels);
        Assert.Equal(stagedOrder.ClOrdId, cancelRequest.ClOrdId);
        Assert.Equal(stagedOrder.ExchangeOrderSide, cancelRequest.OrderSideId);

        var order = await GetOrderAfterProcessingAsync(
            stagedOrder.OrderId,
            OrderStatus.Canceled);

        Assert.Equal(OrderStatus.Canceled, order.OrderStatus);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task SendOrderCancelCommandReturnsNotFoundAndDoesNotSendCancelWhenOrderDoesNotExist()
    {
        var result = await Sender.Send(
            new OrderCancelCommand(long.MaxValue),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("OrderStore.OrderNotFound", result.FirstError.Code);
        Assert.Empty(Exchange.SentOrderCancels);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task SendOrderCancelCommandProcessesCancelRejectWithoutChangingOrderStatus()
    {
        var stagedOrder = await StageOrderAsync();
        await ProcessAcknowledgedExecutionReportAsync(stagedOrder);

        Exchange.RespondToNextOrderCancelWith(cancelRequest =>
            new CancelReject(
                cancelRequest.ClOrdId,
                "Too late to cancel."));

        var result = await Sender.Send(
            new OrderCancelCommand(stagedOrder.OrderId),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));

        var cancelRequest = Assert.Single(Exchange.SentOrderCancels);
        Assert.Equal(stagedOrder.ClOrdId, cancelRequest.ClOrdId);

        var getOrderResult = await Sender.Send(
            new GetOrderQuery(stagedOrder.OrderId),
            CancellationToken.None);

        Assert.False(getOrderResult.IsError, FormatErrors(getOrderResult.Errors));
        Assert.Equal(OrderStatus.New, getOrderResult.Value.OrderStatus);
    }

    [Fact]
    [Trait("Category", "Service")]
    public async Task SendOrderCancelCommandReturnsConflictAndDoesNotSendCancelForTerminalOrder()
    {
        var stagedOrder = await StageOrderAsync();
        await ProcessAcknowledgedExecutionReportAsync(stagedOrder);
        var executionReport = CreateExecutionReport(
            stagedOrder,
            OrderStatus.Canceled,
            0m,
            0m);

        var executionReportResult = await Sender.Send(
            new ProcessExecutionReportCommand(executionReport),
            CancellationToken.None);

        Assert.False(executionReportResult.IsError, FormatErrors(executionReportResult.Errors));

        var result = await Sender.Send(
            new OrderCancelCommand(stagedOrder.OrderId),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("OrderCancel.TerminalOrderStatus", result.FirstError.Code);
        Assert.Empty(Exchange.SentOrderCancels);
    }

    private async Task<OrderIntentResponse> StageOrderAsync()
    {
        var result = await Sender.Send(
            new OrderIntentCommand(
                DateTimeOffset.UtcNow.UtcTicks,
                StrategyOrderSide.Buy,
                ExchangeOrderSide.Unknown,
                0.4500m,
                7),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));

        return result.Value;
    }

    private async Task ProcessAcknowledgedExecutionReportAsync(OrderIntentResponse stagedOrder)
    {
        var result = await Sender.Send(
            new ProcessExecutionReportCommand(
                CreateExecutionReport(
                    stagedOrder,
                    OrderStatus.New,
                    0m,
                    0m)),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));
    }

    private static ExecutionReport CreateExecutionReport(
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
}
