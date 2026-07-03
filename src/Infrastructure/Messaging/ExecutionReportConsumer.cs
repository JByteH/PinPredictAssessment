using System.Threading.Channels;
using MediatR;
using Microsoft.Extensions.Hosting;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;

namespace PinPredict.Oms.Infrastructure.Messaging;

public sealed class ExecutionReportConsumer : BackgroundService, IExecutionReportConsumer
{
    private readonly Dictionary<Guid, string> dirtyExecutionReportIdsByClOrdId = [];
    private readonly Channel<ExecutionReport> executionReports;
    private readonly ISender sender;

    public ExecutionReportConsumer(ISender sender)
    {
        ArgumentNullException.ThrowIfNull(sender);

        this.sender = sender;
        executionReports = Channel.CreateUnbounded<ExecutionReport>(
            new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = false
            });
    }

    public Task EnqueueExecutionReport(
        ExecutionReport executionReport,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(executionReport);

        return executionReports.Writer
            .WriteAsync(executionReport, cancellationToken)
            .AsTask();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var executionReport in executionReports.Reader.ReadAllAsync(stoppingToken))
        {
            await ProcessExecutionReportAsync(executionReport, stoppingToken);
        }
    }

    private async Task ProcessExecutionReportAsync(
        ExecutionReport executionReport,
        CancellationToken cancellationToken)
    {
        if (dirtyExecutionReportIdsByClOrdId.TryGetValue(
            executionReport.ClOrdId,
            out var dirtyExecutionReportId) &&
            !string.Equals(
                dirtyExecutionReportId,
                executionReport.ExecutionReportId,
                StringComparison.Ordinal))
        {
            return;
        }

        var result = await sender.Send(
            new ProcessExecutionReportCommand(executionReport),
            cancellationToken);

        if (result.IsError)
        {
            dirtyExecutionReportIdsByClOrdId[executionReport.ClOrdId] =
                executionReport.ExecutionReportId;

            return;
        }

        if (dirtyExecutionReportIdsByClOrdId.TryGetValue(
            executionReport.ClOrdId,
            out dirtyExecutionReportId) &&
            string.Equals(
                dirtyExecutionReportId,
                executionReport.ExecutionReportId,
                StringComparison.Ordinal))
        {
            dirtyExecutionReportIdsByClOrdId.Remove(executionReport.ClOrdId);
        }
    }
}
