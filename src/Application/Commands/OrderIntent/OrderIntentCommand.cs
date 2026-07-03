using PinPredict.Oms.Application.Common.Commands;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed record OrderIntentCommand(
    long OrderIntentId,
    StrategyOrderSide StrategyOrderSide,
    ExchangeOrderSide ExchangeOrderSide,
    decimal StrategyPrice,
    long StrategyId) : BaseCommand<OrderIntentResponse>;
