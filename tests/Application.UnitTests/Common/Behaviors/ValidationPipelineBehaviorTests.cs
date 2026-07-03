using ErrorOr;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Application.Common.Behaviors;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.UnitTests.Common.Behaviors;

public sealed class ValidationPipelineBehaviorTests
{
    [Theory]
    [MemberData(nameof(InvalidCommands))]
    public async Task HandleReturnsValidationErrorsWithoutCallingNext(
        OrderIntentCommand command,
        string expectedErrorCode)
    {
        var behavior = new ValidationPipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>(
            [new OrderIntentCommandValidator()]);
        var nextCalled = false;

        var result = await behavior.Handle(
            command,
            () =>
            {
                nextCalled = true;
                return Task.FromResult<ErrorOr<OrderIntentResponse>>(CreateResponse());
            },
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.False(nextCalled);
        Assert.Contains(
            result.Errors,
            error => error.Code == expectedErrorCode);
    }

    [Fact]
    public async Task HandleCallsNextWhenValidationSucceeds()
    {
        var behavior = new ValidationPipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>(
            [new OrderIntentCommandValidator()]);
        var command = new OrderIntentCommand(
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7);
        var response = CreateResponse();

        var result = await behavior.Handle(
            command,
            () => Task.FromResult<ErrorOr<OrderIntentResponse>>(response),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(response, result.Value);
    }

    private static OrderIntentResponse CreateResponse()
    {
        return new OrderIntentResponse(
            42,
            1001,
            Guid.NewGuid(),
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7,
            OrderStatus.Staged);
    }

    public static IEnumerable<object[]> InvalidCommands()
    {
        yield return
        [
            CreateCommand(orderIntentId: 0),
            Errors.OrderIntentIdRequired.Code
        ];
        yield return
        [
            CreateCommand(strategyOrderSide: StrategyOrderSide.Unknown),
            Errors.StrategySideRequired.Code
        ];
        yield return
        [
            CreateCommand(strategyPrice: 0m),
            Errors.StrategyPriceOutOfRange.Code
        ];
        yield return
        [
            CreateCommand(strategyPrice: 1.0001m),
            Errors.StrategyPriceOutOfRange.Code
        ];
    }

    private static OrderIntentCommand CreateCommand(
        long orderIntentId = 1001,
        StrategyOrderSide strategyOrderSide = StrategyOrderSide.Buy,
        ExchangeOrderSide exchangeOrderSide = ExchangeOrderSide.Buy,
        decimal strategyPrice = 0.4500m,
        long strategyId = 7)
    {
        return new OrderIntentCommand(
            orderIntentId,
            strategyOrderSide,
            exchangeOrderSide,
            strategyPrice,
            strategyId);
    }
}
