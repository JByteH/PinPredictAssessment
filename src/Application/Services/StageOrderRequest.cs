using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Services;

public sealed record StageOrderRequest(
    Guid ClOrdId,
    long OrderIntentId,
    StrategyOrderSide StrategyOrderSide,
    ExchangeOrderSide ExchangeOrderSide,
    decimal StrategyPrice,
    long StrategyId,
    OrderStatus OrderStatus);
