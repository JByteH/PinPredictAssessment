namespace PinPredict.Oms.Application.Commands;

public sealed record CancelRejectResponse(
    Guid ClOrdId,
    string RejectReason);
