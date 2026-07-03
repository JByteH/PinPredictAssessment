namespace PinPredict.Oms.Application.Orders.ExchangeEmulator;

public sealed record CancelReject(
    Guid ClOrdId,
    string RejectReason);
