using ErrorOr;
using MediatR;

namespace PinPredict.Oms.Application.Common.Commands;

public abstract record BaseCommand<TResponse> : IRequest<ErrorOr<TResponse>>, IBaseCommand
{
    public Guid CommandId { get; init; } = Guid.NewGuid();

    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
}
