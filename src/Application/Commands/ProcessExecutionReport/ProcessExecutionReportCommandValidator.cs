using FluentValidation;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed class ProcessExecutionReportCommandValidator : AbstractValidator<ProcessExecutionReportCommand>
{
    public ProcessExecutionReportCommandValidator()
    {
        RuleFor(command => command.ExecutionReport)
            .NotNull()
            .WithErrorCode(Errors.ExecutionReportRequired.Code)
            .WithMessage(Errors.ExecutionReportRequired.Description);

        When(command => command.ExecutionReport is not null, () =>
        {
            RuleFor(command => command.ExecutionReport.ExecutionReportId)
                .NotEmpty()
                .WithErrorCode(Errors.ExecutionReportIdRequired.Code)
                .WithMessage(Errors.ExecutionReportIdRequired.Description);

            RuleFor(command => command.ExecutionReport.ClOrdId)
                .NotEmpty()
                .WithErrorCode(Errors.ClOrdIdRequired.Code)
                .WithMessage(Errors.ClOrdIdRequired.Description);

            RuleFor(command => command.ExecutionReport.OrderStatusId)
                .Must(orderStatusId => Enum.IsDefined(typeof(OrderStatus), orderStatusId))
                .WithErrorCode(Errors.InvalidOrderStatus.Code)
                .WithMessage(Errors.InvalidOrderStatus.Description);

            When(command => IsFillStatus(command.ExecutionReport.OrderStatusId), () =>
            {
                RuleFor(command => command.ExecutionReport.FillQty)
                    .GreaterThan(0m)
                    .WithErrorCode(Errors.FillQuantityRequired.Code)
                    .WithMessage(Errors.FillQuantityRequired.Description);

                RuleFor(command => command.ExecutionReport.FillPx.Value)
                    .GreaterThan(0m)
                    .WithErrorCode(Errors.FillPriceRequired.Code)
                    .WithMessage(Errors.FillPriceRequired.Description);
            });
        });
    }

    private static bool IsFillStatus(short orderStatusId)
    {
        var orderStatus = (OrderStatus)orderStatusId;

        return orderStatus is OrderStatus.PartiallyFilled or OrderStatus.Filled;
    }
}
