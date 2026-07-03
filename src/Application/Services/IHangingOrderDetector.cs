using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Common.Messaging;

public interface IHangingOrderDetector
{
    Task EnqueueSendOrder(Order order, CancellationToken cancellationToken);

    Task EnqueueExecutionReport(
        ExecutionReport executionReport,
        CancellationToken cancellationToken);
}
