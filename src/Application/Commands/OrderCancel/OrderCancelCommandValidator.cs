using FluentValidation;
using PinPredict.Oms.Application.Common;

namespace PinPredict.Oms.Application.Commands;

public sealed class OrderCancelCommandValidator : AbstractValidator<OrderCancelCommand>
{
    public OrderCancelCommandValidator()
    {
        RuleFor(command => command.OrderId)
            .GreaterThan(0)
            .WithErrorCode(Errors.OrderIdRequired.Code)
            .WithMessage(Errors.OrderIdRequired.Description);
    }
}
