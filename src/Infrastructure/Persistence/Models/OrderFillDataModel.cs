namespace PinPredict.Oms.Infrastructure.Persistence.Models;

public sealed class OrderFillDataModel
{
    public long OrderId { get; set; }

    public decimal TotalQty { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime CreateDateUtc { get; set; }
}
