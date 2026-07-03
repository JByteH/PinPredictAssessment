using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Infrastructure.Common;
using PinPredict.Oms.Infrastructure.Persistence;
using PinPredict.Oms.Infrastructure.UnitTests.Fakes;

namespace PinPredict.Oms.Infrastructure.UnitTests.Persistence;

public sealed class OrderStoreTests
{
    [Fact]
    public async Task StageOrderAsyncReturnsConfigurationErrorWhenConnectionStringIsMissing()
    {
        var orderStore = new MySQLOrderStore(
            new OptionsMonitorStub<DatabaseOptions>(new DatabaseOptions()));

        var result = await orderStore.StageOrderAsync(
            CreateStageOrderRequest(),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(Errors.DatabaseConnectionStringRequired.Code, result.FirstError.Code);
    }

    [Fact]
    public async Task GetOrderAsyncReturnsConfigurationErrorWhenConnectionStringIsMissing()
    {
        var orderStore = new MySQLOrderStore(
            new OptionsMonitorStub<DatabaseOptions>(new DatabaseOptions()));

        var result = await orderStore.GetOrderAsync(42, CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(Errors.DatabaseConnectionStringRequired.Code, result.FirstError.Code);
    }

    [Fact]
    public async Task ProcessFillAsyncReturnsConfigurationErrorWhenConnectionStringIsMissing()
    {
        var orderStore = new MySQLOrderStore(
            new OptionsMonitorStub<DatabaseOptions>(new DatabaseOptions()));

        var result = await orderStore.ProcessFillAsync(
            CreateProcessFillRequest(),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(Errors.DatabaseConnectionStringRequired.Code, result.FirstError.Code);
    }

    [Fact]
    public async Task UpdateOrderStatusAsyncReturnsConfigurationErrorWhenConnectionStringIsMissing()
    {
        var orderStore = new MySQLOrderStore(
            new OptionsMonitorStub<DatabaseOptions>(new DatabaseOptions()));

        var result = await orderStore.UpdateOrderStatusAsync(
            CreateUpdateOrderStatusRequest(),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal(Errors.DatabaseConnectionStringRequired.Code, result.FirstError.Code);
    }

    private static StageOrderRequest CreateStageOrderRequest()
    {
        return new StageOrderRequest(
            Guid.NewGuid(),
            1001,
            StrategyOrderSide.Buy,
            ExchangeOrderSide.Buy,
            0.4500m,
            7,
            OrderStatus.Staged);
    }

    private static ProcessFillRequest CreateProcessFillRequest()
    {
        return new ProcessFillRequest(
            Guid.NewGuid(),
            Guid.NewGuid().ToString(),
            OrderStatus.Filled,
            5m,
            0.4500m);
    }

    private static UpdateOrderStatusRequest CreateUpdateOrderStatusRequest()
    {
        return new UpdateOrderStatusRequest(
            Guid.NewGuid(),
            OrderStatus.Canceled);
    }
}
