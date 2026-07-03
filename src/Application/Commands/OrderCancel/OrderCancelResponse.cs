using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed record OrderCancelResponse(
    long OrderId,
    Guid ClOrdId,
    ExchangeOrderSide ExchangeOrderSide,
    OrderStatus OrderStatus);
