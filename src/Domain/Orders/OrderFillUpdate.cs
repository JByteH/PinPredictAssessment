using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Domain.Orders;

public sealed class OrderFillUpdate
{
    public OrderFillUpdate(
        long orderId,
        string executionReportId,
        decimal fillQuantity,
        DollarValue fillPricePer,
        DollarValue fillPriceTotal,
        DateTime createDateUtc)
    {
        if (orderId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderId), "Order id must be positive.");
        }

        if (string.IsNullOrWhiteSpace(executionReportId))
        {
            throw new ArgumentException("Execution report id is required.", nameof(executionReportId));
        }

        if (fillQuantity <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(fillQuantity), "Fill quantity must be positive.");
        }

        OrderId = orderId;
        ExecutionReportId = executionReportId;
        FillQuantity = fillQuantity;
        FillPricePer = fillPricePer;
        FillPriceTotal = fillPriceTotal;
        CreateDateUtc = createDateUtc;
    }

    public long OrderId { get; }

    public string ExecutionReportId { get; }

    public decimal FillQuantity { get; }

    public DollarValue FillPricePer { get; }

    public DollarValue FillPriceTotal { get; }

    public DateTime CreateDateUtc { get; }
}
