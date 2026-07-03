using ErrorOr;
using MediatR;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Application.Common.Messaging;
using PinPredict.Oms.Application.Orders.ExchangeEmulator;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Commands;

public sealed class OrderCancelCommandHandler(
    IOrderStore orderStore,
    IKafkaProducer kafkaProducer)
    : IRequestHandler<OrderCancelCommand, ErrorOr<OrderCancelResponse>>
{
    public async Task<ErrorOr<OrderCancelResponse>> Handle(
        OrderCancelCommand request,
        CancellationToken cancellationToken)
    {
        var orderResult = await orderStore.GetOrderAsync(request.OrderId, cancellationToken);
        if (orderResult.IsError)
        {
            return orderResult.Errors;
        }

        var order = orderResult.Value;
        if (OrderStatusRules.IsTerminal(order.OrderStatus))
        {
            return Errors.TerminalOrderCannotBeCanceled(order.OrderId, order.OrderStatus);
        }

        await kafkaProducer.SendOrderCancel(
            new SendOrderCancelRequest(
                order.ClOrdId,
                order.ExchangeOrderSide));

        return new OrderCancelResponse(
            order.OrderId,
            order.ClOrdId,
            order.ExchangeOrderSide,
            order.OrderStatus);
    }
}
