using System.Diagnostics.Metrics;

namespace PinPredict.Oms.Application.Common.Behaviors;

public static class BasePipelineMetrics
{
    private static readonly Meter Meter = new("PinPredict.Oms.Application.Commands");
    private static readonly Counter<long> StartedCounter = Meter.CreateCounter<long>("command.started");
    private static readonly Counter<long> CompletedCounter = Meter.CreateCounter<long>("command.completed");
    private static readonly Counter<long> FailedCounter = Meter.CreateCounter<long>("command.failed");
    private static readonly Counter<long> CanceledCounter = Meter.CreateCounter<long>("command.canceled");
    private static readonly Histogram<double> DurationHistogram = Meter.CreateHistogram<double>("command.duration.ms");

    public static void CommandStarted(string commandName)
    {
        StartedCounter.Add(1, new KeyValuePair<string, object?>("command.name", commandName));
    }

    public static void CommandCompleted(string commandName, double elapsedMilliseconds)
    {
        CompletedCounter.Add(1, new KeyValuePair<string, object?>("command.name", commandName));
        DurationHistogram.Record(
            elapsedMilliseconds,
            new KeyValuePair<string, object?>("command.name", commandName),
            new KeyValuePair<string, object?>("command.result", "completed"));
    }

    public static void CommandFailed(string commandName, double elapsedMilliseconds)
    {
        FailedCounter.Add(1, new KeyValuePair<string, object?>("command.name", commandName));
        DurationHistogram.Record(
            elapsedMilliseconds,
            new KeyValuePair<string, object?>("command.name", commandName),
            new KeyValuePair<string, object?>("command.result", "failed"));
    }

    public static void CommandCanceled(string commandName, double elapsedMilliseconds)
    {
        CanceledCounter.Add(1, new KeyValuePair<string, object?>("command.name", commandName));
        DurationHistogram.Record(
            elapsedMilliseconds,
            new KeyValuePair<string, object?>("command.name", commandName),
            new KeyValuePair<string, object?>("command.result", "canceled"));
    }
}
