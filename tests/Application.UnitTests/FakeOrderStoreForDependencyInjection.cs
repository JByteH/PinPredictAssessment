using ErrorOr;
using PinPredict.Oms.Application.Queries;
using PinPredict.Oms.Application.Services;

namespace PinPredict.Oms.Application.UnitTests;

public sealed class FakeOrderStoreForDependencyInjection(long defaultOrderId) : IOrderStore
{
    public int StageCallCount { get; private set; }

    public Task<ErrorOr<long>> StageOrderAsync(
        StageOrderRequest request,
        CancellationToken cancellationToken)
    {
        StageCallCount++;

        return Task.FromResult<ErrorOr<long>>(defaultOrderId);
    }

    public Task<ErrorOr<Order>> GetOrderAsync(
        long orderId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ErrorOr<ProcessFillResult>> ProcessFillAsync(
        ProcessFillRequest request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult<ErrorOr<ProcessFillResult>>(new ProcessFillResult(defaultOrderId, true));
    }

    public Task<ErrorOr<long>> UpdateOrderStatusAsync(
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult<ErrorOr<long>>(defaultOrderId);
    }
}
