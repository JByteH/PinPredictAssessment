namespace PinPredict.Oms.Infrastructure.UnitTests.Fakes;

internal sealed class QueueRandom : Random
{
    private readonly Queue<int> values;

    public QueueRandom(params int[] values)
    {
        this.values = new Queue<int>(values);
    }

    public override int Next(int minValue, int maxValue)
    {
        if (values.Count == 0)
        {
            throw new InvalidOperationException("No queued random values remain.");
        }

        var value = values.Dequeue();

        if (value < minValue || value >= maxValue)
        {
            throw new InvalidOperationException(
                $"Queued random value {value} was outside [{minValue}, {maxValue}).");
        }

        return value;
    }
}
