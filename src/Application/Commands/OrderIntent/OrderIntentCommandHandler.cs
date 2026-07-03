using ErrorOr;
using MediatR;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed class OrderIntentCommandHandler(IOrderStore orderStore)
    : IRequestHandler<OrderIntentCommand, ErrorOr<OrderIntentResponse>>
{
    public async Task<ErrorOr<OrderIntentResponse>> Handle(
        OrderIntentCommand request,
        CancellationToken cancellationToken)
    {
        var exchangeOrderSide = ResolveExchangeOrderSide(
            request.StrategyOrderSide,
            request.ExchangeOrderSide);
        var clOrdId = Guid.NewGuid();
        var orderStatus = OrderStatus.Staged;

        var stageOrderResult = await orderStore.StageOrderAsync(
            new StageOrderRequest(
                clOrdId,
                request.OrderIntentId,
                request.StrategyOrderSide,
                exchangeOrderSide,
                request.StrategyPrice,
                request.StrategyId,
                orderStatus),
            cancellationToken);

        if (stageOrderResult.IsError)
        {
            return stageOrderResult.Errors;
        }

        return new OrderIntentResponse(
            stageOrderResult.Value,
            request.OrderIntentId,
            clOrdId,
            request.StrategyOrderSide,
            exchangeOrderSide,
            request.StrategyPrice,
            request.StrategyId,
            orderStatus);
    }

    private static ExchangeOrderSide ResolveExchangeOrderSide(
        StrategyOrderSide strategyOrderSide,
        ExchangeOrderSide exchangeOrderSide)
    {
        if (exchangeOrderSide != ExchangeOrderSide.Unknown)
        {
            return exchangeOrderSide;
        }

        return strategyOrderSide == StrategyOrderSide.Buy
            ? ExchangeOrderSide.Buy
            : ExchangeOrderSide.Sell;
    }
}
