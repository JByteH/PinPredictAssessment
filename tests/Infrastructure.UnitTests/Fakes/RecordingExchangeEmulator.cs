using PinPredict.Oms.Application.Orders.ExchangeEmulator;

namespace PinPredict.Oms.Infrastructure.UnitTests.Fakes;

internal sealed class RecordingExchangeEmulator : IExchangeEmulator
{
    public SendOrderRequest? LastSendOrderRequest { get; private set; }

    public SendOrderCancelRequest? LastSendOrderCancelRequest { get; private set; }

    public OrderStatusRequest? LastOrderStatusRequest { get; private set; }

    public int SendOrderCallCount { get; private set; }

    public int SendOrderCancelCallCount { get; private set; }

    public int SendOrderStatusRequestCallCount { get; private set; }

    public Task SendOrder(SendOrderRequest request, CancellationToken cancellationToken)
    {
        LastSendOrderRequest = request;
        SendOrderCallCount++;

        return Task.CompletedTask;
    }

    public Task SendOrderCancel(SendOrderCancelRequest request, CancellationToken cancellationToken)
    {
        LastSendOrderCancelRequest = request;
        SendOrderCancelCallCount++;

        return Task.CompletedTask;
    }

    public Task SendOrderStatusRequest(
        OrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        LastOrderStatusRequest = request;
        SendOrderStatusRequestCallCount++;

        return Task.CompletedTask;
    }
}
