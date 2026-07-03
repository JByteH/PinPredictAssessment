using PinPredict.Oms.Application.Common.Commands;

namespace PinPredict.Oms.Application.Commands;

public sealed record OrderCancelCommand(long OrderId) : BaseCommand<OrderCancelResponse>;
