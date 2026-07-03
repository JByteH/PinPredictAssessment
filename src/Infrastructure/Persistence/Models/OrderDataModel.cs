namespace PinPredict.Oms.Infrastructure.Persistence.Models;

public sealed class OrderDataModel
{
    public long OrderId { get; set; }

    public short OrderStatusId { get; set; }

    public Guid ClOrdId { get; set; }

    public long OrderIntentId { get; set; }

    public short StrategyOrderSideId { get; set; }

    public short ExchangeOrderSideId { get; set; }

    public decimal StrategyPrice { get; set; }

    public long StrategyId { get; set; }

    public DateTime CreateDateUtc { get; set; }

    public DateTime UpdateDateUtc { get; set; }
}
