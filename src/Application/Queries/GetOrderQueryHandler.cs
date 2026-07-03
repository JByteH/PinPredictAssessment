using ErrorOr;
using MediatR;
using PinPredict.Oms.Application.Common;
using PinPredict.Oms.Application.Services;

namespace PinPredict.Oms.Application.Queries;

public sealed class GetOrderQueryHandler(IOrderStore orderStore)
    : IRequestHandler<GetOrderQuery, ErrorOr<Order>>
{
    public async Task<ErrorOr<Order>> Handle(
        GetOrderQuery request,
        CancellationToken cancellationToken)
    {
        if (request.OrderId <= 0)
        {
            return Errors.OrderIdRequired;
        }

        return await orderStore.GetOrderAsync(request.OrderId, cancellationToken);
    }
}
