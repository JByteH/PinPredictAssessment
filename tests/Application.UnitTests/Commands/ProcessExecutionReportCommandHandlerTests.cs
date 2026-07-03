using ErrorOr;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Application.UnitTests.Commands;

public sealed class ProcessExecutionReportCommandHandlerTests
{
    [Theory]
    [InlineData(OrderStatus.PartiallyFilled)]
    [InlineData(OrderStatus.Filled)]
    public async Task HandleProcessesFillForFillStatuses(OrderStatus orderStatus)
    {
        var store = new FakeOrderStore(42)
        {
            ProcessFillResult = new ProcessFillResult(84, true)
        };
        var handler = new ProcessExecutionReportCommandHandler(store);
        var executionReport = CreateExecutionReport(orderStatus, 5m, 0.4500m);

        var result = await handler.Handle(
            new ProcessExecutionReportCommand(executionReport),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(84, result.Value.OrderId);
        Assert.Equal(executionReport.ClOrdId, result.Value.ClOrdId);
        Assert.Equal(orderStatus, result.Value.OrderStatus);
        Assert.True(result.Value.ProcessedFill);
        Assert.True(result.Value.FillApplied);

        Assert.Equal(1, store.ProcessFillCallCount);
        Assert.Equal(0, store.UpdateOrderStatusCallCount);
        Assert.Equal(executionReport.ClOrdId, store.LastProcessFillRequest.ClOrdId);
        Assert.Equal(executionReport.ExecutionReportId, store.LastProcessFillRequest.ExecutionReportId);
        Assert.Equal(orderStatus, store.LastProcessFillRequest.NewOrderStatus);
        Assert.Equal(5m, store.LastProcessFillRequest.FillQuantity);
        Assert.Equal(0.4500m, store.LastProcessFillRequest.FillPrice);
    }

    [Fact]
    public async Task HandleUpdatesOrderStatusForNonFillStatus()
    {
        var store = new FakeOrderStore(42)
        {
            UpdateOrderStatusResult = 84
        };
        var handler = new ProcessExecutionReportCommandHandler(store);
        var executionReport = CreateExecutionReport(OrderStatus.Canceled, 0m, 0m);

        var result = await handler.Handle(
            new ProcessExecutionReportCommand(executionReport),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(84, result.Value.OrderId);
        Assert.Equal(executionReport.ClOrdId, result.Value.ClOrdId);
        Assert.Equal(OrderStatus.Canceled, result.Value.OrderStatus);
        Assert.False(result.Value.ProcessedFill);
        Assert.False(result.Value.FillApplied);

        Assert.Equal(0, store.ProcessFillCallCount);
        Assert.Equal(1, store.UpdateOrderStatusCallCount);
        Assert.Equal(executionReport.ClOrdId, store.LastUpdateOrderStatusRequest.ClOrdId);
        Assert.Equal(OrderStatus.Canceled, store.LastUpdateOrderStatusRequest.NewOrderStatus);
    }

    [Fact]
    public async Task HandleUpdatesOrderStatusForNewAcknowledgementStatus()
    {
        var store = new FakeOrderStore(42)
        {
            UpdateOrderStatusResult = 84
        };
        var handler = new ProcessExecutionReportCommandHandler(store);
        var executionReport = CreateExecutionReport(OrderStatus.New, 0m, 0m);

        var result = await handler.Handle(
            new ProcessExecutionReportCommand(executionReport),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(84, result.Value.OrderId);
        Assert.Equal(OrderStatus.New, result.Value.OrderStatus);
        Assert.False(result.Value.ProcessedFill);
        Assert.False(result.Value.FillApplied);

        Assert.Equal(0, store.ProcessFillCallCount);
        Assert.Equal(1, store.UpdateOrderStatusCallCount);
        Assert.Equal(executionReport.ClOrdId, store.LastUpdateOrderStatusRequest.ClOrdId);
        Assert.Equal(OrderStatus.New, store.LastUpdateOrderStatusRequest.NewOrderStatus);
    }

    [Fact]
    public async Task HandleReturnsStoreErrorWhenProcessFillFails()
    {
        var error = Error.Failure(
            code: "OrderStore.ProcessFillFailed",
            description: "Unable to process fill.");
        var store = new FakeOrderStore(42)
        {
            ProcessFillResult = error
        };
        var handler = new ProcessExecutionReportCommandHandler(store);
        var executionReport = CreateExecutionReport(OrderStatus.Filled, 5m, 0.4500m);

        var result = await handler.Handle(
            new ProcessExecutionReportCommand(executionReport),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(error.Code, result.FirstError.Code);
        Assert.Equal(1, store.ProcessFillCallCount);
        Assert.Equal(0, store.UpdateOrderStatusCallCount);
    }

    [Fact]
    public async Task HandleReturnsStoreErrorWhenUpdateOrderStatusFails()
    {
        var error = Error.Failure(
            code: "OrderStore.UpdateOrderStatusFailed",
            description: "Unable to update order status.");
        var store = new FakeOrderStore(42)
        {
            UpdateOrderStatusResult = error
        };
        var handler = new ProcessExecutionReportCommandHandler(store);
        var executionReport = CreateExecutionReport(OrderStatus.Rejected, 0m, 0m);

        var result = await handler.Handle(
            new ProcessExecutionReportCommand(executionReport),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(error.Code, result.FirstError.Code);
        Assert.Equal(0, store.ProcessFillCallCount);
        Assert.Equal(1, store.UpdateOrderStatusCallCount);
    }

    private static ExecutionReport CreateExecutionReport(
        OrderStatus orderStatus,
        decimal fillQty,
        decimal fillPx)
    {
        return new ExecutionReport(
            Guid.NewGuid().ToString(),
            Guid.NewGuid(),
            (short)ExchangeOrderSide.Buy,
            new DollarValue(fillPx),
            fillQty,
            (short)orderStatus);
    }
}
