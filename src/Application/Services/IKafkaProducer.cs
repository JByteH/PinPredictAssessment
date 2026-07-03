using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Common.Messaging;

public interface IKafkaProducer
{
    Task SendOrderIntent(Order order);

    Task SendOrderCancel(SendOrderCancelRequest request);

    Task SendOrderStatusRequest(OrderStatusRequest request);

    Task SendExecutionReport(ExecutionReport executionReport);

    Task SendCancelReject(CancelReject cancelReject);
}
