using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Orders.ExchangeEmulator;

public sealed record OrderStatusRequest(
    Guid ClOrdId,
    ExchangeOrderSide OrderSideId);
