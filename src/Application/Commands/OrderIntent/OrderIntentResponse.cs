using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed record OrderIntentResponse(
    long OrderId,
    long OrderIntentId,
    Guid ClOrdId,
    StrategyOrderSide StrategyOrderSide,
    ExchangeOrderSide ExchangeOrderSide,
    decimal StrategyPrice,
    long StrategyId,
    OrderStatus OrderStatus);
