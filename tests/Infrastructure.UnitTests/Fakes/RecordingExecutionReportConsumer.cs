using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;

namespace PinPredict.Oms.Infrastructure.UnitTests.Fakes;

internal sealed class RecordingExecutionReportConsumer : IExecutionReportConsumer
{
    public ExecutionReport? LastExecutionReport { get; private set; }

    public CancellationToken LastCancellationToken { get; private set; }

    public int EnqueueCallCount { get; private set; }

    public Task EnqueueExecutionReport(
        ExecutionReport executionReport,
        CancellationToken cancellationToken)
    {
        LastExecutionReport = executionReport;
        LastCancellationToken = cancellationToken;
        EnqueueCallCount++;

        return Task.CompletedTask;
    }
}
