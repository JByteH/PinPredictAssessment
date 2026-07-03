using PinPredict.Oms.Domain.ValueObjects;

namespace PinPredict.Oms.Application.Orders.ExchangeEmulator;

public sealed record ExecutionReport(
    string ExecutionReportId,
    Guid ClOrdId,
    short OrderSideId,
    DollarValue FillPx,
    decimal FillQty,
    short OrderStatusId);
