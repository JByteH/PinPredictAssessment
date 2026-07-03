using ServiceStack;

namespace PinPredict.Oms.Endpoint.HttpEndpoints;

[Route("/orders/{OrderId}", "GET")]
public sealed class GetOrderHttpRequest : IReturn<GetOrderHttpResponse>
{
    public long OrderId { get; set; }
}
