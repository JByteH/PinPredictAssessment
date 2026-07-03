using FluentValidation;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed class OrderIntentCommandValidator : AbstractValidator<OrderIntentCommand>
{
    public OrderIntentCommandValidator()
    {
        RuleFor(command => command.OrderIntentId)
            .GreaterThan(0)
            .WithErrorCode(Errors.OrderIntentIdRequired.Code)
            .WithMessage(Errors.OrderIntentIdRequired.Description);

        RuleFor(command => command.StrategyId)
            .GreaterThan(0)
            .WithErrorCode(Errors.StrategyIdRequired.Code)
            .WithMessage(Errors.StrategyIdRequired.Description);

        RuleFor(command => command.StrategyOrderSide)
            .Must(orderSide => orderSide is StrategyOrderSide.Buy or StrategyOrderSide.Sell)
            .WithErrorCode(Errors.StrategySideRequired.Code)
            .WithMessage(Errors.StrategySideRequired.Description);

        RuleFor(command => command.ExchangeOrderSide)
            .Must(Enum.IsDefined)
            .WithErrorCode(Errors.InvalidExchangeSide.Code)
            .WithMessage(Errors.InvalidExchangeSide.Description);

        RuleFor(command => command.StrategyPrice)
            .Must(strategyPrice => strategyPrice > 0m && strategyPrice <= 1m)
            .WithErrorCode(Errors.StrategyPriceOutOfRange.Code)
            .WithMessage(Errors.StrategyPriceOutOfRange.Description);
    }
}
