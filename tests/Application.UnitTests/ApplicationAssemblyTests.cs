using ApplicationAssemblyReference = PinPredict.Oms.Application.AssemblyReference;
using DomainAssemblyReference = PinPredict.Oms.Domain.AssemblyReference;

namespace PinPredict.Oms.Application.UnitTests;

public sealed class ApplicationAssemblyTests
{
    [Fact]
    public void ApplicationAssemblyLoads()
    {
        Assert.Equal("PinPredict.Oms.Application", typeof(ApplicationAssemblyReference).Assembly.GetName().Name);
    }

    [Fact]
    public void ApplicationCanReferenceDomain()
    {
        Assert.Equal("PinPredict.Oms.Domain", typeof(DomainAssemblyReference).Assembly.GetName().Name);
    }
}
