using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Services;

public sealed record UpdateOrderStatusRequest(
    Guid ClOrdId,
    OrderStatus NewOrderStatus);
