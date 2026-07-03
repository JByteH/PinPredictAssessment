using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Domain.Orders;

public sealed class Order
{
    public Order(
        long orderId,
        OrderStatus orderStatus,
        Guid clOrdId,
        long orderIntentId,
        StrategyOrderSide strategyOrderSide,
        ExchangeOrderSide exchangeOrderSide,
        DollarValue strategyPrice,
        int orderQty,
        long strategyId,
        DateTime createDateUtc,
        DateTime updateDateUtc)
    {
        if (clOrdId == Guid.Empty)
        {
            throw new ArgumentException("Client order id is required.", nameof(clOrdId));
        }

        if (orderIntentId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderIntentId), "Order intent id must be positive.");
        }

        if (strategyId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(strategyId), "Strategy id must be positive.");
        }

        if (orderQty <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderQty), "Order quantity must be positive.");
        }

        OrderId = orderId;
        OrderStatus = orderStatus;
        ClOrdId = clOrdId;
        OrderIntentId = orderIntentId;
        StrategyOrderSide = strategyOrderSide;
        ExchangeOrderSide = exchangeOrderSide;
        StrategyPrice = strategyPrice;
        OrderQty = orderQty;
        StrategyId = strategyId;
        CreateDateUtc = createDateUtc;
        UpdateDateUtc = updateDateUtc;
    }

    public long OrderId { get; }

    public OrderStatus OrderStatus { get; private set; }

    public Guid ClOrdId { get; }

    public long OrderIntentId { get; }

    public StrategyOrderSide StrategyOrderSide { get; }

    public ExchangeOrderSide ExchangeOrderSide { get; }

    public DollarValue StrategyPrice { get; }

    public int OrderQty { get; }

    public long StrategyId { get; }

    public DateTime CreateDateUtc { get; }

    public DateTime UpdateDateUtc { get; private set; }

    public void ApplyStatus(OrderStatus orderStatus, DateTime updateDateUtc)
    {
        if (OrderStatusRules.IsTerminal(OrderStatus))
        {
            throw new InvalidOperationException("Terminal order status cannot be changed.");
        }

        OrderStatus = orderStatus;
        UpdateDateUtc = updateDateUtc;
    }
}
