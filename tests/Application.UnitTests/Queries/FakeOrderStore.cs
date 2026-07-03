using ErrorOr;
using PinPredict.Oms.Application.Services;
using QueryOrder = PinPredict.Oms.Application.Queries.Order;

namespace PinPredict.Oms.Application.UnitTests.Queries;

public sealed class FakeOrderStore(ErrorOr<QueryOrder> getOrderResult) : IOrderStore
{
    public int GetOrderCallCount { get; private set; }

    public long LastOrderId { get; private set; }

    public Task<ErrorOr<long>> StageOrderAsync(
        StageOrderRequest request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ErrorOr<QueryOrder>> GetOrderAsync(
        long orderId,
        CancellationToken cancellationToken)
    {
        LastOrderId = orderId;
        GetOrderCallCount++;

        return Task.FromResult(getOrderResult);
    }

    public Task<ErrorOr<ProcessFillResult>> ProcessFillAsync(
        ProcessFillRequest request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ErrorOr<long>> UpdateOrderStatusAsync(
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
