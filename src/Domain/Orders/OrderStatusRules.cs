namespace PinPredict.Oms.Domain.Orders;

public static class OrderStatusRules
{
    public static bool IsTerminal(OrderStatus orderStatus)
    {
        return orderStatus is OrderStatus.Filled
            or OrderStatus.DoneForDay
            or OrderStatus.Canceled
            or OrderStatus.Rejected
            or OrderStatus.Expired;
    }
}
