namespace PinPredict.Oms.Domain.ValueObjects;

public readonly record struct CentsValue
{
    public CentsValue(decimal value)
    {
        if (value < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Cents value cannot be negative.");
        }

        Value = value;
    }

    public decimal Value { get; }

    public DollarValue ToDollarValue()
    {
        return new DollarValue(Value / 100m);
    }
}
