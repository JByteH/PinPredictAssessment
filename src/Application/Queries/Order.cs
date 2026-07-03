using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Queries;

public sealed record Order(
    long OrderId,
    OrderStatus OrderStatus,
    Guid ClOrdId,
    long OrderIntentId,
    StrategyOrderSide StrategyOrderSide,
    ExchangeOrderSide ExchangeOrderSide,
    decimal StrategyPrice,
    long StrategyId,
    DateTime CreateDateUtc,
    DateTime UpdateDateUtc,
    decimal TotalFillQty,
    decimal TotalFillPrice,
    IReadOnlyList<Fill> Fills);
