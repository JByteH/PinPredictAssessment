using ErrorOr;
using MediatR;

namespace PinPredict.Oms.Application.Queries;

public sealed record GetOrderQuery(long OrderId) : IRequest<ErrorOr<Order>>;
