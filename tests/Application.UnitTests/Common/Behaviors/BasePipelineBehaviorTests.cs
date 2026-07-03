using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;
using PinPredict.Oms.Application.Commands;
using PinPredict.Oms.Application.Common.Behaviors;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.UnitTests.Common.Behaviors;

public sealed class BasePipelineBehaviorTests
{
    [Fact]
    public async Task HandleReturnsUnexpectedErrorWhenCommandThrows()
    {
        var behavior = new BasePipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>(
            NullLogger<BasePipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>>.Instance);
        var command = new OrderIntentCommand(
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7);

        var result = await behavior.Handle(
            command,
            ThrowInvalidOperation,
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("Application.UnhandledException", result.FirstError.Code);
    }

    [Fact]
    public async Task HandleReturnsSuccessfulResponseWhenCommandSucceeds()
    {
        var behavior = new BasePipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>(
            NullLogger<BasePipelineBehavior<OrderIntentCommand, ErrorOr<OrderIntentResponse>>>.Instance);
        var command = new OrderIntentCommand(
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7);
        var response = new OrderIntentResponse(
            42,
            1001,
            Guid.NewGuid(),
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7,
            OrderStatus.Staged);

        var result = await behavior.Handle(
            command,
            () => Task.FromResult<ErrorOr<OrderIntentResponse>>(response),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(response, result.Value);
    }

    private static Task<ErrorOr<OrderIntentResponse>> ThrowInvalidOperation()
    {
        throw new InvalidOperationException("pipeline test failure");
    }
}
