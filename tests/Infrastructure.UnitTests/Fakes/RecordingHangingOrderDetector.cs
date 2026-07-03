using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.UnitTests.Fakes;

internal sealed class RecordingHangingOrderDetector : IHangingOrderDetector
{
    public Order? LastOrder { get; private set; }

    public ExecutionReport? LastExecutionReport { get; private set; }

    public int EnqueueSendOrderCallCount { get; private set; }

    public int EnqueueExecutionReportCallCount { get; private set; }

    public Task EnqueueSendOrder(Order order, CancellationToken cancellationToken)
    {
        LastOrder = order;
        EnqueueSendOrderCallCount++;

        return Task.CompletedTask;
    }

    public Task EnqueueExecutionReport(
        ExecutionReport executionReport,
        CancellationToken cancellationToken)
    {
        LastExecutionReport = executionReport;
        EnqueueExecutionReportCallCount++;

        return Task.CompletedTask;
    }
}
