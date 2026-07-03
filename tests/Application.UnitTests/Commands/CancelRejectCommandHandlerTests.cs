using Microsoft.Extensions.Logging;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Application.UnitTests.Fakes;

namespace PinPredict.Oms.Application.UnitTests.Commands;

public sealed class CancelRejectCommandHandlerTests
{
    [Fact]
    public async Task HandleLogsError()
    {
        var logger = new RecordingLogger<CancelRejectCommandHandler>();
        var handler = new CancelRejectCommandHandler(logger);
        var cancelReject = new CancelReject(Guid.NewGuid(), "Too late to cancel.");

        var result = await handler.Handle(
            new CancelRejectCommand(cancelReject),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(cancelReject.ClOrdId, result.Value.ClOrdId);
        Assert.Equal(cancelReject.RejectReason, result.Value.RejectReason);
        Assert.Contains(
            logger.Entries,
            entry => entry.LogLevel == LogLevel.Error
                && entry.Message.Contains(cancelReject.ClOrdId.ToString(), StringComparison.Ordinal)
                && entry.Message.Contains(cancelReject.RejectReason, StringComparison.Ordinal));
    }
}
