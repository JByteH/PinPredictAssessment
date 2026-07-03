using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.Messaging;

internal sealed class NoopHangingOrderDetector : IHangingOrderDetector
{
    private NoopHangingOrderDetector()
    {
    }

    public static NoopHangingOrderDetector Instance { get; } = new();

    public Task EnqueueSendOrder(Order order, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Task EnqueueExecutionReport(
        ExecutionReport executionReport,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
