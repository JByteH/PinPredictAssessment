using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Domain.Orders;

public sealed class OrderFill
{
    public OrderFill(long orderId, decimal totalQuantity, DollarValue totalPrice, DateTime createDateUtc)
    {
        if (orderId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderId), "Order id must be positive.");
        }

        if (totalQuantity < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(totalQuantity), "Total quantity cannot be negative.");
        }

        OrderId = orderId;
        TotalQuantity = totalQuantity;
        TotalPrice = totalPrice;
        CreateDateUtc = createDateUtc;
    }

    public long OrderId { get; }

    public decimal TotalQuantity { get; }

    public DollarValue TotalPrice { get; }

    public DateTime CreateDateUtc { get; }
}
