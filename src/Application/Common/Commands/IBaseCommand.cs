namespace PinPredict.Oms.Application.Common.Commands;

public interface IBaseCommand
{
    Guid CommandId { get; }

    DateTimeOffset CreatedAtUtc { get; }
}
