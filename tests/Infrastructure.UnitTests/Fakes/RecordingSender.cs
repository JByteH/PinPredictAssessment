using ErrorOr;
using MediatR;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Infrastructure.UnitTests.Fakes;

internal sealed class RecordingSender : ISender
{
    public ErrorOr<ProcessExecutionReportResponse> ProcessExecutionReportResult { get; set; } =
        new ProcessExecutionReportResponse(
            1,
            Guid.NewGuid(),
            OrderStatus.Filled,
            true,
            true);

    public ErrorOr<CancelRejectResponse> CancelRejectResult { get; set; } =
        new CancelRejectResponse(
            Guid.NewGuid(),
            "Cancel rejected.");

    public Queue<ErrorOr<ProcessExecutionReportResponse>> ProcessExecutionReportResults { get; } = new();

    public List<object> Requests { get; } = [];

    public object? LastRequest { get; private set; }

    public CancellationToken LastCancellationToken { get; private set; }

    public int SendCallCount { get; private set; }

    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        LastRequest = request;
        Requests.Add(request);
        LastCancellationToken = cancellationToken;
        SendCallCount++;

        if (request is ProcessExecutionReportCommand)
        {
            var result = ProcessExecutionReportResults.Count > 0
                ? ProcessExecutionReportResults.Dequeue()
                : ProcessExecutionReportResult;

            return Task.FromResult((TResponse)(object)result);
        }

        if (request is CancelRejectCommand)
        {
            return Task.FromResult((TResponse)(object)CancelRejectResult);
        }

        throw new NotImplementedException("RecordingSender only supports execution report and cancel reject commands.");
    }

    public Task<object?> Send(
        object request,
        CancellationToken cancellationToken = default)
    {
        LastRequest = request;
        Requests.Add(request);
        LastCancellationToken = cancellationToken;
        SendCallCount++;

        return Task.FromResult<object?>(null);
    }

    Task ISender.Send<TRequest>(
        TRequest request,
        CancellationToken cancellationToken)
    {
        LastRequest = request;
        Requests.Add(request);
        LastCancellationToken = cancellationToken;
        SendCallCount++;

        return Task.CompletedTask;
    }

    public IAsyncEnumerable<TResponse> CreateStream<TResponse>(
        IStreamRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public IAsyncEnumerable<object?> CreateStream(
        object request,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
