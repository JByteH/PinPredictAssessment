using ErrorOr;
using MediatR;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed class ProcessExecutionReportCommandHandler(IOrderStore orderStore)
    : IRequestHandler<ProcessExecutionReportCommand, ErrorOr<ProcessExecutionReportResponse>>
{
    public async Task<ErrorOr<ProcessExecutionReportResponse>> Handle(
        ProcessExecutionReportCommand request,
        CancellationToken cancellationToken)
    {
        var executionReport = request.ExecutionReport;
        var orderStatus = (OrderStatus)executionReport.OrderStatusId;

        if (orderStatus is OrderStatus.PartiallyFilled or OrderStatus.Filled)
        {
            var processFillResult = await orderStore.ProcessFillAsync(
                new ProcessFillRequest(
                    executionReport.ClOrdId,
                    executionReport.ExecutionReportId,
                    orderStatus,
                    executionReport.FillQty,
                    executionReport.FillPx.Value),
                cancellationToken);

            if (processFillResult.IsError)
            {
                return processFillResult.Errors;
            }

            return new ProcessExecutionReportResponse(
                processFillResult.Value.OrderId,
                executionReport.ClOrdId,
                orderStatus,
                true,
                processFillResult.Value.WasApplied);
        }

        var updateStatusResult = await orderStore.UpdateOrderStatusAsync(
            new UpdateOrderStatusRequest(
                executionReport.ClOrdId,
                orderStatus),
            cancellationToken);

        if (updateStatusResult.IsError)
        {
            return updateStatusResult.Errors;
        }

        return new ProcessExecutionReportResponse(
            updateStatusResult.Value,
            executionReport.ClOrdId,
            orderStatus,
            false,
            false);
    }
}
