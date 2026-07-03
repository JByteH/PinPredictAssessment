using ErrorOr;
using PinPredict.Oms.Domain.Orders;

namespace PinPredict.Oms.Application.Common;

public static class Errors
{
    public static readonly Error OrderIntentIdRequired = Error.Validation(
        code: "OrderIntent.OrderIntentIdRequired",
        description: "Order intent id must be positive.");

    public static readonly Error StrategyIdRequired = Error.Validation(
        code: "OrderIntent.StrategyIdRequired",
        description: "Strategy id must be positive.");

    public static readonly Error StrategySideRequired = Error.Validation(
        code: "OrderIntent.StrategySideRequired",
        description: "Strategy side must be Buy or Sell.");

    public static readonly Error InvalidExchangeSide = Error.Validation(
        code: "OrderIntent.InvalidExchangeSide",
        description: "Exchange side must be Unknown, Buy, or Sell.");

    public static readonly Error StrategyPriceOutOfRange = Error.Validation(
        code: "OrderIntent.StrategyPriceOutOfRange",
        description: "Strategy price must be greater than 0 and less than or equal to 1.");

    public static readonly Error ExecutionReportRequired = Error.Validation(
        code: "ExecutionReport.ExecutionReportRequired",
        description: "Execution report is required.");

    public static readonly Error ExecutionReportIdRequired = Error.Validation(
        code: "ExecutionReport.ExecutionReportIdRequired",
        description: "Execution report id is required.");

    public static readonly Error ClOrdIdRequired = Error.Validation(
        code: "ExecutionReport.ClOrdIdRequired",
        description: "Client order id is required.");

    public static readonly Error InvalidOrderStatus = Error.Validation(
        code: "ExecutionReport.InvalidOrderStatus",
        description: "Order status must be a defined order status.");

    public static readonly Error FillQuantityRequired = Error.Validation(
        code: "ExecutionReport.FillQuantityRequired",
        description: "Fill quantity must be positive for filled execution reports.");

    public static readonly Error FillPriceRequired = Error.Validation(
        code: "ExecutionReport.FillPriceRequired",
        description: "Fill price must be positive for filled execution reports.");

    public static readonly Error OrderIdRequired = Error.Validation(
        code: "Order.OrderIdRequired",
        description: "Order id must be positive.");

    public static readonly Error CancelRejectRequired = Error.Validation(
        code: "CancelReject.CancelRejectRequired",
        description: "Cancel reject is required.");

    public static readonly Error CancelRejectClOrdIdRequired = Error.Validation(
        code: "CancelReject.ClOrdIdRequired",
        description: "Client order id is required.");

    public static readonly Error CancelRejectReasonRequired = Error.Validation(
        code: "CancelReject.RejectReasonRequired",
        description: "Cancel reject reason is required.");

    public static Error TerminalOrderCannotBeCanceled(long orderId, OrderStatus orderStatus)
    {
        return Error.Conflict(
            code: "OrderCancel.TerminalOrderStatus",
            description: $"Order {orderId} is {orderStatus}, which is terminal and cannot be canceled.");
    }
}
