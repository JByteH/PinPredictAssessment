using Microsoft.Extensions.Options;

namespace PinPredict.Oms.Infrastructure.UnitTests.Fakes;

public sealed class OptionsMonitorStub<TOptions>(TOptions currentValue) : IOptionsMonitor<TOptions>
{
    public TOptions CurrentValue => currentValue;

    public TOptions Get(string? name)
    {
        return currentValue;
    }

    public IDisposable? OnChange(Action<TOptions, string?> listener)
    {
        return null;
    }
}
