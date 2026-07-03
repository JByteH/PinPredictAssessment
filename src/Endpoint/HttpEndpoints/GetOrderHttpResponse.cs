namespace PinPredict.Oms.Endpoint.HttpEndpoints;

public sealed class GetOrderHttpResponse
{
    public OrderHttpDto Order { get; set; } = new();
}
