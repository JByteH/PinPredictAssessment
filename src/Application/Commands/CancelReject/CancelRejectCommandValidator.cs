using FluentValidation;
using PinPredict.Oms.Application.Common;

namespace PinPredict.Oms.Application.Commands;

public sealed class CancelRejectCommandValidator : AbstractValidator<CancelRejectCommand>
{
    public CancelRejectCommandValidator()
    {
        RuleFor(command => command.CancelReject)
            .NotNull()
            .WithErrorCode(Errors.CancelRejectRequired.Code)
            .WithMessage(Errors.CancelRejectRequired.Description);

        When(command => command.CancelReject is not null, () =>
        {
            RuleFor(command => command.CancelReject.ClOrdId)
                .NotEmpty()
                .WithErrorCode(Errors.CancelRejectClOrdIdRequired.Code)
                .WithMessage(Errors.CancelRejectClOrdIdRequired.Description);

            RuleFor(command => command.CancelReject.RejectReason)
                .NotEmpty()
                .WithErrorCode(Errors.CancelRejectReasonRequired.Code)
                .WithMessage(Errors.CancelRejectReasonRequired.Description);
        });
    }
}
