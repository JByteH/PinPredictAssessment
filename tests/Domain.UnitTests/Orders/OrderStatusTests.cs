using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Domain.UnitTests.Orders;

public sealed class OrderStatusTests
{
    [Fact]
    public void StagedStatusUsesInternalCustomValue()
    {
        Assert.Equal(100, (short)OrderStatus.Staged);
    }

    [Fact]
    public void FixNumericStatusesUseExpectedValues()
    {
        Assert.Equal(0, (short)OrderStatus.New);
        Assert.Equal(1, (short)OrderStatus.PartiallyFilled);
        Assert.Equal(2, (short)OrderStatus.Filled);
    }

    [Fact]
    public void FixAlphaStatusesUseInternalNumericIds()
    {
        Assert.Equal(10, (short)OrderStatus.PendingNew);
        Assert.Equal(14, (short)OrderStatus.PendingReplace);
    }

    [Theory]
    [InlineData(OrderStatus.Filled)]
    [InlineData(OrderStatus.DoneForDay)]
    [InlineData(OrderStatus.Canceled)]
    [InlineData(OrderStatus.Rejected)]
    [InlineData(OrderStatus.Expired)]
    public void TerminalStatusesAreRecognized(OrderStatus orderStatus)
    {
        Assert.True(OrderStatusRules.IsTerminal(orderStatus));
    }

    [Theory]
    [InlineData(OrderStatus.Staged)]
    [InlineData(OrderStatus.New)]
    [InlineData(OrderStatus.PartiallyFilled)]
    [InlineData(OrderStatus.PendingCancel)]
    public void NonTerminalStatusesAreRecognized(OrderStatus orderStatus)
    {
        Assert.False(OrderStatusRules.IsTerminal(orderStatus));
    }
}
