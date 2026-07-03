namespace PinPredict.Oms.Application.Services;

public sealed record ProcessFillResult(
    long OrderId,
    bool WasApplied);
