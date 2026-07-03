using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Domain.UnitTests.Orders;

public sealed class OrderTests
{
    [Fact]
    public void ApplyStatusUpdatesNonTerminalOrder()
    {
        var order = CreateOrder(OrderStatus.New);
        var updateDateUtc = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc);

        order.ApplyStatus(OrderStatus.PartiallyFilled, updateDateUtc);

        Assert.Equal(OrderStatus.PartiallyFilled, order.OrderStatus);
        Assert.Equal(updateDateUtc, order.UpdateDateUtc);
    }

    [Fact]
    public void ApplyStatusRejectsTerminalOrderTransition()
    {
        var order = CreateOrder(OrderStatus.Filled);

        Assert.Throws<InvalidOperationException>(() =>
            order.ApplyStatus(OrderStatus.Canceled, DateTime.UtcNow));
    }

    [Fact]
    public void ConstructorRejectsEmptyClientOrderId()
    {
        Assert.Throws<ArgumentException>(() =>
            new Order(
                1,
                OrderStatus.Staged,
                Guid.Empty,
                10,
                StrategyOrderSide.Buy,
                ExchangeOrderSide.Buy,
                new DollarValue(0.4500m),
                10,
                20,
                DateTime.UtcNow,
                DateTime.UtcNow));
    }

    [Fact]
    public void ConstructorRejectsNonPositiveOrderQuantity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Order(
                1,
                OrderStatus.Staged,
                Guid.NewGuid(),
                10,
                StrategyOrderSide.Buy,
                ExchangeOrderSide.Buy,
                new DollarValue(0.4500m),
                0,
                20,
                DateTime.UtcNow,
                DateTime.UtcNow));
    }

    private static Order CreateOrder(OrderStatus orderStatus)
    {
        var now = new DateTime(2026, 7, 1, 11, 0, 0, DateTimeKind.Utc);

        return new Order(
            1,
            orderStatus,
            Guid.NewGuid(),
            10,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            10,
            20,
            now,
            now);
    }
}
