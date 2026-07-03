namespace PinPredict.Oms.Infrastructure.Exchange;

internal enum MockOrderExecutionOutcome
{
    Canceled = 0,
    Rejected = 1,
    Filled = 2,
    PartiallyFilledCanceled = 3,
    PartiallyFilledFilled = 4
}
