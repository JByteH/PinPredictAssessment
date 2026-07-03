using PinPredict.Oms.Domain.Orders;
using QueryOrder = PinPredict.Oms.Application.Queries.Order;

namespace PinPredict.Oms.Endpoint.HttpEndpoints;

public sealed class OrderHttpDto
{
    public long OrderId { get; set; }

    public OrderStatus OrderStatus { get; set; }

    public Guid ClOrdId { get; set; }

    public long OrderIntentId { get; set; }

    public StrategyOrderSide StrategyOrderSide { get; set; }

    public ExchangeOrderSide ExchangeOrderSide { get; set; }

    public decimal StrategyPrice { get; set; }

    public long StrategyId { get; set; }

    public DateTime CreateDateUtc { get; set; }

    public DateTime UpdateDateUtc { get; set; }

    public decimal TotalFillQty { get; set; }

    public decimal TotalFillPrice { get; set; }

    public List<FillHttpDto> Fills { get; set; } = [];

    public static OrderHttpDto FromOrder(QueryOrder order)
    {
        return new OrderHttpDto
        {
            OrderId = order.OrderId,
            OrderStatus = order.OrderStatus,
            ClOrdId = order.ClOrdId,
            OrderIntentId = order.OrderIntentId,
            StrategyOrderSide = order.StrategyOrderSide,
            ExchangeOrderSide = order.ExchangeOrderSide,
            StrategyPrice = order.StrategyPrice,
            StrategyId = order.StrategyId,
            CreateDateUtc = order.CreateDateUtc,
            UpdateDateUtc = order.UpdateDateUtc,
            TotalFillQty = order.TotalFillQty,
            TotalFillPrice = order.TotalFillPrice,
            Fills = order.Fills.Select(FillHttpDto.FromFill).ToList()
        };
    }
}
