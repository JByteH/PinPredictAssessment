using System.Net;
using ErrorOr;
using MediatR;
using PinPredict.Oms.Application.Queries;
using ServiceStack;

namespace PinPredict.Oms.Endpoint.HttpEndpoints;

public sealed class GetOrderHttpEndpoint : Service
{
    public async Task<object> Get(GetOrderHttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(Request);

        var sender = Request.GetRequiredService<ISender>();
        var result = await sender.Send(
            new GetOrderQuery(request.OrderId),
            CancellationToken.None);

        if (!result.IsError)
        {
            return new GetOrderHttpResponse
            {
                Order = OrderHttpDto.FromOrder(result.Value)
            };
        }

        throw ToHttpError(result.FirstError);
    }

    private static HttpError ToHttpError(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => HttpStatusCode.BadRequest,
            ErrorType.NotFound => HttpStatusCode.NotFound,
            ErrorType.Conflict => HttpStatusCode.Conflict,
            ErrorType.Unauthorized => HttpStatusCode.Unauthorized,
            ErrorType.Forbidden => HttpStatusCode.Forbidden,
            _ => HttpStatusCode.InternalServerError
        };

        return new HttpError(statusCode, error.Code, error.Description);
    }
}
