namespace PinPredict.Oms.Application.Orders.ExchangeEmulator;

public interface IExchangeEmulator
{
    Task SendOrder(SendOrderRequest request, CancellationToken cancellationToken);

    Task SendOrderCancel(SendOrderCancelRequest request, CancellationToken cancellationToken);

    Task SendOrderStatusRequest(
        OrderStatusRequest request,
        CancellationToken cancellationToken);
}
