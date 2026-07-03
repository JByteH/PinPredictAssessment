using PinPredict.Oms.Application.Orders.ExchangeEmulator;

namespace PinPredict.Oms.Application.Common.Messaging;

public interface IExecutionReportConsumer
{
    Task EnqueueExecutionReport(
        ExecutionReport executionReport,
        CancellationToken cancellationToken);
}
