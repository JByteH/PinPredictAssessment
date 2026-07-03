using DomainAssemblyReference = PinPredict.Oms.Domain.AssemblyReference;

namespace PinPredict.Oms.Domain.UnitTests;

public sealed class DomainAssemblyTests
{
    [Fact]
    public void DomainAssemblyLoads()
    {
        Assert.Equal("PinPredict.Oms.Domain", typeof(DomainAssemblyReference).Assembly.GetName().Name);
    }
}
