using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.ServiceTests;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.Commands;

public sealed class OrderIntentCommandServiceTests(ITestOutputHelper output)
    : ServiceTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task SendOrderIntentCommandStagesOrderInDatabase()
    {
        var command = CreateCommand();

        var result = await Sender.Send(command, CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));
        Assert.True(result.Value.OrderId > 0);
        Assert.Equal(command.OrderIntentId, result.Value.OrderIntentId);
        Assert.NotEqual(Guid.Empty, result.Value.ClOrdId);
        Assert.Equal(StrategyOrderSide.Buy, result.Value.StrategyOrderSide);
        Assert.Equal(ExchangeOrderSide.Buy, result.Value.ExchangeOrderSide);
        Assert.Equal(OrderStatus.Staged, result.Value.OrderStatus);

        Output.WriteLine($"Staged order {result.Value.OrderId} for intent {result.Value.OrderIntentId}.");
    }

    private static OrderIntentCommand CreateCommand()
    {
        return new OrderIntentCommand(
            DateTimeOffset.UtcNow.UtcTicks,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Unknown,
            0.4500m,
            7);
    }
}
