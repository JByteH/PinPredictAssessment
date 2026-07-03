using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.Messaging;

internal sealed record HangingOrder(
    Guid ClOrdId,
    ExchangeOrderSide OrderSideId,
    DateTime StagedDateUtc);
