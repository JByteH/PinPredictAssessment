using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Orders.ExchangeEmulator;

public sealed record SendOrderCancelRequest(
    Guid ClOrdId,
    ExchangeOrderSide OrderSideId);
