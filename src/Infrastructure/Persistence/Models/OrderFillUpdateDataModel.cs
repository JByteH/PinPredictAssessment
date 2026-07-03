namespace PinPredict.Oms.Infrastructure.Persistence.Models;

public sealed class OrderFillUpdateDataModel
{
    public long OrderId { get; set; }

    public string ExecutionReportId { get; set; } = string.Empty;

    public decimal FillQty { get; set; }

    public decimal FillPricePer { get; set; }

    public decimal FillPriceTotal { get; set; }

    public DateTime CreateDateUtc { get; set; }
}
