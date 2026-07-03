using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.UnitTests.Fakes;

internal sealed class RecordingKafkaProducer : IKafkaProducer
{
    public List<Order> Orders { get; } = [];

    public List<SendOrderCancelRequest> OrderCancelRequests { get; } = [];

    public List<OrderStatusRequest> OrderStatusRequests { get; } = [];

    public List<ExecutionReport> ExecutionReports { get; } = [];

    public List<CancelReject> CancelRejects { get; } = [];

    public Task SendOrderIntent(Order order)
    {
        Orders.Add(order);

        return Task.CompletedTask;
    }

    public Task SendOrderCancel(SendOrderCancelRequest request)
    {
        OrderCancelRequests.Add(request);

        return Task.CompletedTask;
    }

    public Task SendOrderStatusRequest(OrderStatusRequest request)
    {
        OrderStatusRequests.Add(request);

        return Task.CompletedTask;
    }

    public Task SendExecutionReport(ExecutionReport executionReport)
    {
        ExecutionReports.Add(executionReport);

        return Task.CompletedTask;
    }

    public Task SendCancelReject(CancelReject cancelReject)
    {
        CancelRejects.Add(cancelReject);

        return Task.CompletedTask;
    }
}
