using ErrorOr;
using MediatR;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Domain.ValueObjects;
using PinPredict.Oms.Infrastructure.Messaging;
using PinPredict.Oms.Infrastructure.UnitTests.Fakes;

namespace PinPredict.Oms.Infrastructure.UnitTests.Messaging;

public sealed class ExecutionReportConsumerTests
{
    [Fact]
    public async Task EnqueuedExecutionReportSendsProcessExecutionReportCommand()
    {
        var sender = new RecordingSender();
        var consumer = new ExecutionReportConsumer(sender);
        var executionReport = CreateExecutionReport();

        await consumer.StartAsync(CancellationToken.None);

        try
        {
            await consumer.EnqueueExecutionReport(executionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 1);

            Assert.Equal(1, sender.SendCallCount);
            var command = Assert.IsType<ProcessExecutionReportCommand>(sender.LastRequest);
            Assert.Same(executionReport, command.ExecutionReport);
        }
        finally
        {
            await consumer.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task FailedExecutionReportMarksClOrdIdDirtyAndSkipsDifferentReportForSameClOrdId()
    {
        var sender = new RecordingSender();
        var consumer = new ExecutionReportConsumer(sender);
        var clOrdId = Guid.NewGuid();
        var failedExecutionReport = CreateExecutionReport(clOrdId, "exec-1");
        var skippedExecutionReport = CreateExecutionReport(clOrdId, "exec-2");
        sender.ProcessExecutionReportResults.Enqueue(CreateErrorResult());

        await consumer.StartAsync(CancellationToken.None);

        try
        {
            await consumer.EnqueueExecutionReport(failedExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 1);

            await consumer.EnqueueExecutionReport(skippedExecutionReport, CancellationToken.None);
            await Task.Delay(TimeSpan.FromMilliseconds(100), CancellationToken.None);

            Assert.Equal(1, sender.SendCallCount);
            var command = Assert.Single(sender.Requests.OfType<ProcessExecutionReportCommand>());
            Assert.Same(failedExecutionReport, command.ExecutionReport);
        }
        finally
        {
            await consumer.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task DirtyExecutionReportCanRetryAndClearDirtyClOrdIdAfterSuccess()
    {
        var sender = new RecordingSender();
        var consumer = new ExecutionReportConsumer(sender);
        var clOrdId = Guid.NewGuid();
        var dirtyExecutionReport = CreateExecutionReport(clOrdId, "exec-1");
        var blockedExecutionReport = CreateExecutionReport(clOrdId, "exec-2");
        sender.ProcessExecutionReportResults.Enqueue(CreateErrorResult());
        sender.ProcessExecutionReportResults.Enqueue(CreateSuccessResult(clOrdId));
        sender.ProcessExecutionReportResults.Enqueue(CreateSuccessResult(clOrdId));

        await consumer.StartAsync(CancellationToken.None);

        try
        {
            await consumer.EnqueueExecutionReport(dirtyExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 1);

            await consumer.EnqueueExecutionReport(blockedExecutionReport, CancellationToken.None);
            await Task.Delay(TimeSpan.FromMilliseconds(100), CancellationToken.None);
            Assert.Equal(1, sender.SendCallCount);

            await consumer.EnqueueExecutionReport(dirtyExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 2);

            await consumer.EnqueueExecutionReport(blockedExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 3);

            var executionReportIds = sender.Requests
                .OfType<ProcessExecutionReportCommand>()
                .Select(command => command.ExecutionReport.ExecutionReportId)
                .ToArray();
            Assert.Equal(
                ["exec-1", "exec-1", "exec-2"],
                executionReportIds);
        }
        finally
        {
            await consumer.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task DirtyExecutionReportRetryFailureKeepsClOrdIdDirty()
    {
        var sender = new RecordingSender();
        var consumer = new ExecutionReportConsumer(sender);
        var clOrdId = Guid.NewGuid();
        var dirtyExecutionReport = CreateExecutionReport(clOrdId, "exec-1");
        var blockedExecutionReport = CreateExecutionReport(clOrdId, "exec-2");
        sender.ProcessExecutionReportResults.Enqueue(CreateErrorResult());
        sender.ProcessExecutionReportResults.Enqueue(CreateErrorResult());

        await consumer.StartAsync(CancellationToken.None);

        try
        {
            await consumer.EnqueueExecutionReport(dirtyExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 1);

            await consumer.EnqueueExecutionReport(dirtyExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 2);

            await consumer.EnqueueExecutionReport(blockedExecutionReport, CancellationToken.None);
            await Task.Delay(TimeSpan.FromMilliseconds(100), CancellationToken.None);

            Assert.Equal(2, sender.SendCallCount);
            var executionReportIds = sender.Requests
                .OfType<ProcessExecutionReportCommand>()
                .Select(command => command.ExecutionReport.ExecutionReportId)
                .ToArray();
            Assert.Equal(
                ["exec-1", "exec-1"],
                executionReportIds);
        }
        finally
        {
            await consumer.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task DirtyClOrdIdDoesNotBlockDifferentClOrdId()
    {
        var sender = new RecordingSender();
        var consumer = new ExecutionReportConsumer(sender);
        var dirtyExecutionReport = CreateExecutionReport(Guid.NewGuid(), "exec-1");
        var otherExecutionReport = CreateExecutionReport(Guid.NewGuid(), "exec-2");
        sender.ProcessExecutionReportResults.Enqueue(CreateErrorResult());
        sender.ProcessExecutionReportResults.Enqueue(CreateSuccessResult(otherExecutionReport.ClOrdId));

        await consumer.StartAsync(CancellationToken.None);

        try
        {
            await consumer.EnqueueExecutionReport(dirtyExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 1);

            await consumer.EnqueueExecutionReport(otherExecutionReport, CancellationToken.None);
            await WaitForSendCountAsync(sender, 2);

            var commands = sender.Requests
                .OfType<ProcessExecutionReportCommand>()
                .ToArray();
            Assert.Same(dirtyExecutionReport, commands[0].ExecutionReport);
            Assert.Same(otherExecutionReport, commands[1].ExecutionReport);
        }
        finally
        {
            await consumer.StopAsync(CancellationToken.None);
        }
    }

    private static ExecutionReport CreateExecutionReport()
    {
        return CreateExecutionReport(Guid.NewGuid(), Guid.NewGuid().ToString());
    }

    private static ExecutionReport CreateExecutionReport(
        Guid clOrdId,
        string executionReportId)
    {
        return new ExecutionReport(
            executionReportId,
            clOrdId,
            (short)ExchangeOrderSide.Buy,
            new DollarValue(0.4500m),
            10m,
            (short)OrderStatus.Filled);
    }

    private static ErrorOr<ProcessExecutionReportResponse> CreateSuccessResult(Guid clOrdId)
    {
        return new ProcessExecutionReportResponse(
            1,
            clOrdId,
            OrderStatus.Filled,
            true,
            true);
    }

    private static ErrorOr<ProcessExecutionReportResponse> CreateErrorResult()
    {
        return Error.Failure(
            code: "OrderStore.ProcessFillFailed",
            description: "Unable to process execution report.");
    }

    private static async Task WaitForSendCountAsync(
        RecordingSender sender,
        int expectedSendCallCount)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(3);

        while (sender.SendCallCount < expectedSendCallCount && DateTimeOffset.UtcNow < deadline)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(10), CancellationToken.None);
        }

        Assert.True(
            sender.SendCallCount >= expectedSendCallCount,
            $"Expected the execution report consumer to send {expectedSendCallCount} command(s).");
    }
}
