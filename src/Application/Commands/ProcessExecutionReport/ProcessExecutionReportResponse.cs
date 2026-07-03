using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed record ProcessExecutionReportResponse(
    long OrderId,
    Guid ClOrdId,
    OrderStatus OrderStatus,
    bool ProcessedFill,
    bool FillApplied);
