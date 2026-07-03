using ErrorOr;

namespace PinPredict.Oms.Infrastructure.Common;

public static class Errors
{
    public static readonly Error DatabaseConnectionStringRequired = Error.Failure(
        code: "Database.ConnectionStringRequired",
        description: "Database connection string is required.");

    public static readonly Error StageOrderMissingOrderId = Error.Unexpected(
        code: "OrderStore.StageOrderMissingOrderId",
        description: "StageOrder did not return an order id.");

    public static Error StageOrderFailed(string description)
    {
        return Error.Failure(
            code: "OrderStore.StageOrderFailed",
            description: description);
    }

    public static readonly Error ProcessFillMissingResult = Error.Unexpected(
        code: "OrderStore.ProcessFillMissingResult",
        description: "ProcessFill did not return a result.");

    public static Error ProcessFillFailed(string description)
    {
        return Error.Failure(
            code: "OrderStore.ProcessFillFailed",
            description: description);
    }

    public static readonly Error UpdateOrderStatusMissingOrderId = Error.Unexpected(
        code: "OrderStore.UpdateOrderStatusMissingOrderId",
        description: "UpdateOrderStatus did not return an order id.");

    public static Error UpdateOrderStatusFailed(string description)
    {
        return Error.Failure(
            code: "OrderStore.UpdateOrderStatusFailed",
            description: description);
    }

    public static Error OrderNotFound(long orderId)
    {
        return Error.NotFound(
            code: "OrderStore.OrderNotFound",
            description: $"Order {orderId} was not found.");
    }

    public static Error GetOrderFailed(string description)
    {
        return Error.Failure(
            code: "OrderStore.GetOrderFailed",
            description: description);
    }
}
