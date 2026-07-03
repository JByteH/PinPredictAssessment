using Funq;
using ServiceStack;

namespace PinPredict.Oms.Endpoint;

public sealed class AppHost : AppHostBase
{
    public AppHost()
        : base("PinPredict OMS", typeof(AppHost).Assembly)
    {
    }

    public override void Configure(Container container)
    {
    }
}
