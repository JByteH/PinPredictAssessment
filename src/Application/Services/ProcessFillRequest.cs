using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Services;

public sealed record ProcessFillRequest(
    Guid ClOrdId,
    string ExecutionReportId,
    OrderStatus NewOrderStatus,
    decimal FillQuantity,
    decimal FillPrice);
