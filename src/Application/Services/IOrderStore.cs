using ErrorOr;
using PinPredict.Oms.Application.Queries;

namespace PinPredict.Oms.Application.Services;

public interface IOrderStore
{
    Task<ErrorOr<long>> StageOrderAsync(
        StageOrderRequest request,
        CancellationToken cancellationToken);

    Task<ErrorOr<Order>> GetOrderAsync(
        long orderId,
        CancellationToken cancellationToken);

    Task<ErrorOr<ProcessFillResult>> ProcessFillAsync(
        ProcessFillRequest request,
        CancellationToken cancellationToken);

    Task<ErrorOr<long>> UpdateOrderStatusAsync(
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken);
}
