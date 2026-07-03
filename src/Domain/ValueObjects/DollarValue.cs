namespace PinPredict.Oms.Domain.ValueObjects;

public readonly record struct DollarValue
{
    public DollarValue(decimal value)
    {
        if (value < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Dollar value cannot be negative.");
        }

        Value = value;
    }

    public decimal Value { get; }

    public CentsValue ToCentsValue()
    {
        return new CentsValue(Value * 100m);
    }
}
