using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Domain.UnitTests.ValueObjects;

public sealed class MoneyValueTests
{
    [Fact]
    public void DollarValueConvertsToCentsValue()
    {
        var dollars = new DollarValue(0.6250m);

        var cents = dollars.ToCentsValue();

        Assert.Equal(62.5000m, cents.Value);
    }

    [Fact]
    public void CentsValueConvertsToDollarValue()
    {
        var cents = new CentsValue(62.5000m);

        var dollars = cents.ToDollarValue();

        Assert.Equal(0.6250m, dollars.Value);
    }

    [Fact]
    public void DollarValueRejectsNegativeValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DollarValue(-0.01m));
    }

    [Fact]
    public void CentsValueRejectsNegativeValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CentsValue(-1m));
    }
}
