using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.Messaging;

internal sealed record SentOrderHangingOrderDetectorMessage(
    Order Order)
    : HangingOrderDetectorMessage;
