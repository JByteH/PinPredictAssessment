using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PinPredict.Oms.Application.Commands;

public sealed class CancelRejectCommandHandler(ILogger<CancelRejectCommandHandler> logger)
    : IRequestHandler<CancelRejectCommand, ErrorOr<CancelRejectResponse>>
{
    public Task<ErrorOr<CancelRejectResponse>> Handle(
        CancelRejectCommand request,
        CancellationToken cancellationToken)
    {
        var cancelReject = request.CancelReject;

        logger.LogError(
            "Order cancel rejected for {ClOrdId}: {RejectReason}",
            cancelReject.ClOrdId,
            cancelReject.RejectReason);

        return Task.FromResult<ErrorOr<CancelRejectResponse>>(
            new CancelRejectResponse(
                cancelReject.ClOrdId,
                cancelReject.RejectReason));
    }
}
