using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;

namespace PinPredict.Oms.ServiceTests.Fakes;

public sealed class ScriptedExchangeEmulator : IExchangeEmulator
{
    private readonly Queue<Func<SendOrderRequest, CancellationToken, Task>> orderResponses = new();
    private readonly Queue<Func<SendOrderCancelRequest, CancellationToken, Task>> cancelResponses = new();
    private readonly Queue<Func<OrderStatusRequest, CancellationToken, Task>> statusRequestResponses = new();
    private Func<ExecutionReport, Task> publishExecutionReport = _ =>
        throw new InvalidOperationException("Configure an execution report publisher before using report responses.");
    private Func<CancelReject, Task> publishCancelReject = _ =>
        throw new InvalidOperationException("Configure a cancel reject publisher before using cancel reject responses.");

    public List<SendOrderRequest> SentOrders { get; } = [];

    public List<SendOrderCancelRequest> SentOrderCancels { get; } = [];

    public List<OrderStatusRequest> SentOrderStatusRequests { get; } = [];

    public int PendingOrderResponseCount => orderResponses.Count;

    public int PendingCancelResponseCount => cancelResponses.Count;

    public int PendingStatusRequestResponseCount => statusRequestResponses.Count;

    public void UseKafkaProducer(IKafkaProducer kafkaProducer)
    {
        ArgumentNullException.ThrowIfNull(kafkaProducer);

        publishExecutionReport = kafkaProducer.SendExecutionReport;
        publishCancelReject = kafkaProducer.SendCancelReject;
    }

    public void ResponseWith(ExecutionReport executionReport)
    {
        ArgumentNullException.ThrowIfNull(executionReport);

        ResponseWith(_ => executionReport);
    }

    public void ResponseWith(IReadOnlyCollection<ExecutionReport> executionReports)
    {
        ArgumentNullException.ThrowIfNull(executionReports);

        ResponseWith(_ => executionReports);
    }

    public void ResponseWith(Func<SendOrderRequest, ExecutionReport> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        RespondWith(request => PublishExecutionReportAsync(response(request)));
    }

    public void ResponseWith(Func<SendOrderRequest, IReadOnlyCollection<ExecutionReport>> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        RespondWith(request => PublishExecutionReportsAsync(response(request)));
    }

    public void ResponseWith(Func<SendOrderRequest, Task> response)
    {
        RespondWith(response);
    }

    public void ResponseWith(Func<SendOrderRequest, CancellationToken, Task> response)
    {
        RespondWith(response);
    }

    public void ResponseWith(Action<SendOrderRequest> response)
    {
        RespondWith(response);
    }

    public void RespondWith(Func<SendOrderRequest, Task> response)
    {
        RespondToNextOrderWith(response);
    }

    public void RespondWith(Func<SendOrderRequest, CancellationToken, Task> response)
    {
        RespondToNextOrderWith(response);
    }

    public void RespondWith(Action<SendOrderRequest> response)
    {
        RespondToNextOrderWith(response);
    }

    public void RespondToNextOrderWith(Func<SendOrderRequest, Task> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        orderResponses.Enqueue((request, cancellationToken) => response(request));
    }

    public void RespondToNextOrderWith(Func<SendOrderRequest, CancellationToken, Task> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        orderResponses.Enqueue(response);
    }

    public void RespondToNextOrderWith(Action<SendOrderRequest> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        orderResponses.Enqueue((request, cancellationToken) =>
        {
            response(request);

            return Task.CompletedTask;
        });
    }

    public void RespondToNextOrderCancelWith(Func<SendOrderCancelRequest, Task> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        cancelResponses.Enqueue((request, cancellationToken) => response(request));
    }

    public void RespondToNextOrderCancelWith(Func<SendOrderCancelRequest, CancellationToken, Task> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        cancelResponses.Enqueue(response);
    }

    public void RespondToNextOrderCancelWith(Action<SendOrderCancelRequest> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        cancelResponses.Enqueue((request, cancellationToken) =>
        {
            response(request);

            return Task.CompletedTask;
        });
    }

    public void RespondToNextOrderCancelWith(ExecutionReport executionReport)
    {
        ArgumentNullException.ThrowIfNull(executionReport);

        RespondToNextOrderCancelWith(_ => PublishExecutionReportAsync(executionReport));
    }

    public void RespondToNextOrderCancelWith(Func<SendOrderCancelRequest, ExecutionReport> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        RespondToNextOrderCancelWith(request => PublishExecutionReportAsync(response(request)));
    }

    public void RespondToNextOrderCancelWith(CancelReject cancelReject)
    {
        ArgumentNullException.ThrowIfNull(cancelReject);

        RespondToNextOrderCancelWith(_ => PublishCancelRejectAsync(cancelReject));
    }

    public void RespondToNextOrderCancelWith(Func<SendOrderCancelRequest, CancelReject> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        RespondToNextOrderCancelWith(request => PublishCancelRejectAsync(response(request)));
    }

    public void RespondToNextOrderStatusRequestWith(Func<OrderStatusRequest, Task> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        statusRequestResponses.Enqueue((request, cancellationToken) => response(request));
    }

    public void RespondToNextOrderStatusRequestWith(
        Func<OrderStatusRequest, CancellationToken, Task> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        statusRequestResponses.Enqueue(response);
    }

    public void RespondToNextOrderStatusRequestWith(Action<OrderStatusRequest> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        statusRequestResponses.Enqueue((request, cancellationToken) =>
        {
            response(request);

            return Task.CompletedTask;
        });
    }

    public void RespondToNextOrderStatusRequestWith(ExecutionReport executionReport)
    {
        ArgumentNullException.ThrowIfNull(executionReport);

        RespondToNextOrderStatusRequestWith(_ => PublishExecutionReportAsync(executionReport));
    }

    public void RespondToNextOrderStatusRequestWith(
        Func<OrderStatusRequest, ExecutionReport> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        RespondToNextOrderStatusRequestWith(request => PublishExecutionReportAsync(response(request)));
    }

    public async Task SendOrder(
        SendOrderRequest request,
        CancellationToken cancellationToken)
    {
        SentOrders.Add(request);

        if (orderResponses.Count == 0)
        {
            return;
        }

        await orderResponses.Dequeue()(request, cancellationToken);
    }

    public async Task SendOrderCancel(
        SendOrderCancelRequest request,
        CancellationToken cancellationToken)
    {
        SentOrderCancels.Add(request);

        if (cancelResponses.Count == 0)
        {
            return;
        }

        await cancelResponses.Dequeue()(request, cancellationToken);
    }

    public async Task SendOrderStatusRequest(
        OrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        SentOrderStatusRequests.Add(request);

        if (statusRequestResponses.Count == 0)
        {
            return;
        }

        await statusRequestResponses.Dequeue()(request, cancellationToken);
    }

    private Task PublishExecutionReportAsync(ExecutionReport executionReport)
    {
        ArgumentNullException.ThrowIfNull(executionReport);

        return publishExecutionReport(executionReport);
    }

    private Task PublishCancelRejectAsync(CancelReject cancelReject)
    {
        ArgumentNullException.ThrowIfNull(cancelReject);

        return publishCancelReject(cancelReject);
    }

    private async Task PublishExecutionReportsAsync(IReadOnlyCollection<ExecutionReport> executionReports)
    {
        ArgumentNullException.ThrowIfNull(executionReports);

        foreach (var executionReport in executionReports)
        {
            await PublishExecutionReportAsync(executionReport);
        }
    }
}
