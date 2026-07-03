using PinPredict.Oms.Application.Orders.ExchangeEmulator;

namespace PinPredict.Oms.Infrastructure.Messaging;

internal sealed record ExecutionReportHangingOrderDetectorMessage(
    ExecutionReport ExecutionReport)
    : HangingOrderDetectorMessage;
