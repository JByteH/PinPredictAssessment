using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Queries;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.ServiceTests;
using Xunit.Abstractions;

namespace PinPredict.Oms.ServiceTests.Queries;

public sealed class GetOrderQueryServiceTests(ITestOutputHelper output)
    : ServiceTestBase(output)
{
    [Fact]
    [Trait("Category", "Service")]
    public async Task SendGetOrderQueryReturnsPersistedOrder()
    {
        var command = CreateCommand();
        var commandResult = await Sender.Send(command, CancellationToken.None);
        Assert.False(commandResult.IsError, FormatErrors(commandResult.Errors));

        var result = await Sender.Send(
            new GetOrderQuery(commandResult.Value.OrderId),
            CancellationToken.None);

        Assert.False(result.IsError, FormatErrors(result.Errors));
        Assert.Equal(commandResult.Value.OrderId, result.Value.OrderId);
        Assert.Equal(command.OrderIntentId, result.Value.OrderIntentId);
        Assert.Equal(commandResult.Value.ClOrdId, result.Value.ClOrdId);
        Assert.Equal(OrderStatus.Staged, result.Value.OrderStatus);
        Assert.Equal(0m, result.Value.TotalFillQty);
        Assert.Equal(0m, result.Value.TotalFillPrice);
        Assert.Empty(result.Value.Fills);

        Output.WriteLine($"Loaded order {result.Value.OrderId}.");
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
