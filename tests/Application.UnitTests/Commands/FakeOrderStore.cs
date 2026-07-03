using ErrorOr;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;
using QueryOrder = PinPredict.Oms.Application.Queries.Order;

namespace PinPredict.Oms.Application.UnitTests.Commands;

public sealed class FakeOrderStore(ErrorOr<long> stageOrderResult) : IOrderStore
{
    public StageOrderRequest LastStageOrderRequest { get; private set; } = null!;

    public ProcessFillRequest LastProcessFillRequest { get; private set; } = null!;

    public UpdateOrderStatusRequest LastUpdateOrderStatusRequest { get; private set; } = null!;

    public ErrorOr<QueryOrder> GetOrderResult { get; set; } = CreateOrder();

    public ErrorOr<ProcessFillResult> ProcessFillResult { get; set; } = new ProcessFillResult(42, true);

    public ErrorOr<long> UpdateOrderStatusResult { get; set; } = 42;

    public long LastOrderId { get; private set; }

    public int StageCallCount { get; private set; }

    public int GetOrderCallCount { get; private set; }

    public int ProcessFillCallCount { get; private set; }

    public int UpdateOrderStatusCallCount { get; private set; }

    public Task<ErrorOr<long>> StageOrderAsync(
        StageOrderRequest request,
        CancellationToken cancellationToken)
    {
        LastStageOrderRequest = request;
        StageCallCount++;

        return Task.FromResult(stageOrderResult);
    }

    public Task<ErrorOr<ProcessFillResult>> ProcessFillAsync(
        ProcessFillRequest request,
        CancellationToken cancellationToken)
    {
        LastProcessFillRequest = request;
        ProcessFillCallCount++;

        return Task.FromResult(ProcessFillResult);
    }

    public Task<ErrorOr<long>> UpdateOrderStatusAsync(
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        LastUpdateOrderStatusRequest = request;
        UpdateOrderStatusCallCount++;

        return Task.FromResult(UpdateOrderStatusResult);
    }

    public Task<ErrorOr<QueryOrder>> GetOrderAsync(
        long orderId,
        CancellationToken cancellationToken)
    {
        LastOrderId = orderId;
        GetOrderCallCount++;

        return Task.FromResult(GetOrderResult);
    }

    private static QueryOrder CreateOrder()
    {
        var now = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc);

        return new QueryOrder(
            42,
            OrderStatus.Staged,
            Guid.NewGuid(),
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7,
            now,
            now,
            0m,
            0m,
            []);
    }
}
