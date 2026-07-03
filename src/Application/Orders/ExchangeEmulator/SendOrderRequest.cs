using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Application.Orders.ExchangeEmulator;

public sealed record SendOrderRequest(
    Guid ClOrdId,
    ExchangeOrderSide OrderSideId,
    DollarValue OrderPx,
    int OrderQty);
