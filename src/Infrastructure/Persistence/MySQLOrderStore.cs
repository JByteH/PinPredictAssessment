using System.Data;
using System.Data.Common;
using System.Globalization;
using ErrorOr;
using Microsoft.Extensions.Options;
using MySqlConnector;
using PinPredict.Oms.Application.Services;
using PinPredict.Oms.Domain.Orders;
using PinPredict.Oms.Infrastructure.Common;
using QueryFill = PinPredict.Oms.Application.Queries.Fill;
using QueryOrder = PinPredict.Oms.Application.Queries.Order;

namespace PinPredict.Oms.Infrastructure.Persistence;

public sealed class MySQLOrderStore(IOptionsMonitor<DatabaseOptions> databaseOptions) : IOrderStore
{
    private const string StageOrderProcedureName = "Oms.StageOrder";
    private const string ProcessFillProcedureName = "Oms.ProcessFill";
    private const string UpdateOrderStatusProcedureName = "Oms.UpdateOrderStatus";
    private const string GetOrderSql = """
        SELECT
            orders.OrderId,
            orders.OrderStatusId,
            orders.ClOrdId,
            orders.OrderIntentId,
            orders.StrategyOrderSideId,
            orders.ExchangeOrderSideId,
            orders.StrategyPrice,
            orders.StrategyId,
            orders.CreateDateUtc,
            orders.UpdateDateUtc,
            COALESCE(orderFill.TotalQty, 0) AS TotalFillQty,
            COALESCE(orderFill.TotalPrice, 0) AS TotalFillPrice
        FROM Oms.`Order` orders
        LEFT JOIN Oms.OrderFill orderFill ON orderFill.OrderId = orders.OrderId
        WHERE orders.OrderId = @pOrderId;
        """;
    private const string GetOrderFillsSql = """
        SELECT
            FillPricePer AS FillPx,
            FillQty,
            ExecutionReportId
        FROM Oms.OrderFillUpdate
        WHERE OrderId = @pOrderId
        ORDER BY CreateDateUtc, ExecutionReportId;
        """;

    public async Task<ErrorOr<long>> StageOrderAsync(
        StageOrderRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var connectionString = databaseOptions.CurrentValue.ConnectionString;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return Errors.DatabaseConnectionStringRequired;
        }

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = StageOrderProcedureName;
            command.CommandType = CommandType.StoredProcedure;

            AddParameter(command, "pClOrdId", request.ClOrdId.ToString(), DbType.String);
            AddParameter(command, "pOrderIntentId", request.OrderIntentId, DbType.Int64);
            AddParameter(command, "pStrategyOrderSideId", (short)request.StrategyOrderSide, DbType.Int16);
            AddParameter(command, "pExchangeOrderSideId", (short)request.ExchangeOrderSide, DbType.Int16);
            AddParameter(command, "pStrategyPrice", request.StrategyPrice, DbType.Decimal);
            AddParameter(command, "pStrategyId", request.StrategyId, DbType.Int64);
            AddParameter(command, "pOrderStatusId", (short)request.OrderStatus, DbType.Int16);

            var result = await command.ExecuteScalarAsync(cancellationToken);
            if (result is null || result == DBNull.Value)
            {
                return Errors.StageOrderMissingOrderId;
            }

            return Convert.ToInt64(result, CultureInfo.InvariantCulture);
        }
        catch (DbException exception)
        {
            return Errors.StageOrderFailed(exception.Message);
        }
    }

    public async Task<ErrorOr<ProcessFillResult>> ProcessFillAsync(
        ProcessFillRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var connectionString = databaseOptions.CurrentValue.ConnectionString;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return Errors.DatabaseConnectionStringRequired;
        }

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = ProcessFillProcedureName;
            command.CommandType = CommandType.StoredProcedure;

            AddParameter(command, "pClOrdId", request.ClOrdId.ToString(), DbType.String);
            AddParameter(command, "pExecutionReportId", request.ExecutionReportId, DbType.String);
            AddParameter(command, "pNewOrderStatusId", (short)request.NewOrderStatus, DbType.Int16);
            AddParameter(command, "pFillQty", request.FillQuantity, DbType.Decimal);
            AddParameter(command, "pFillPrice", request.FillPrice, DbType.Decimal);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return Errors.ProcessFillMissingResult;
            }

            var wasApplied = Convert.ToInt32(reader["WasApplied"], CultureInfo.InvariantCulture) == 1;
            var orderId = Convert.ToInt64(reader["OrderId"], CultureInfo.InvariantCulture);

            return new ProcessFillResult(orderId, wasApplied);
        }
        catch (DbException exception)
        {
            return Errors.ProcessFillFailed(exception.Message);
        }
    }

    public async Task<ErrorOr<long>> UpdateOrderStatusAsync(
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var connectionString = databaseOptions.CurrentValue.ConnectionString;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return Errors.DatabaseConnectionStringRequired;
        }

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = UpdateOrderStatusProcedureName;
            command.CommandType = CommandType.StoredProcedure;

            AddParameter(command, "pClOrdId", request.ClOrdId.ToString(), DbType.String);
            AddParameter(command, "pNewOrderStatusId", (short)request.NewOrderStatus, DbType.Int16);

            var result = await command.ExecuteScalarAsync(cancellationToken);
            if (result is null || result == DBNull.Value)
            {
                return Errors.UpdateOrderStatusMissingOrderId;
            }

            return Convert.ToInt64(result, CultureInfo.InvariantCulture);
        }
        catch (DbException exception)
        {
            return Errors.UpdateOrderStatusFailed(exception.Message);
        }
    }

    public async Task<ErrorOr<QueryOrder>> GetOrderAsync(
        long orderId,
        CancellationToken cancellationToken)
    {
        var connectionString = databaseOptions.CurrentValue.ConnectionString;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return Errors.DatabaseConnectionStringRequired;
        }

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = GetOrderSql;
            command.CommandType = CommandType.Text;
            AddParameter(command, "@pOrderId", orderId, DbType.Int64);

            long persistedOrderId;
            OrderStatus orderStatus;
            Guid clOrdId;
            long orderIntentId;
            StrategyOrderSide strategyOrderSide;
            ExchangeOrderSide exchangeOrderSide;
            decimal strategyPrice;
            long strategyId;
            DateTime createDateUtc;
            DateTime updateDateUtc;
            decimal totalFillQty;
            decimal totalFillPrice;

            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                if (!await reader.ReadAsync(cancellationToken))
                {
                    return Errors.OrderNotFound(orderId);
                }

                persistedOrderId = reader.GetInt64(reader.GetOrdinal("OrderId"));
                orderStatus = (OrderStatus)reader.GetInt16(reader.GetOrdinal("OrderStatusId"));
                clOrdId = reader.GetGuid(reader.GetOrdinal("ClOrdId"));
                orderIntentId = reader.GetInt64(reader.GetOrdinal("OrderIntentId"));
                strategyOrderSide = (StrategyOrderSide)reader.GetInt16(reader.GetOrdinal("StrategyOrderSideId"));
                exchangeOrderSide = (ExchangeOrderSide)reader.GetInt16(reader.GetOrdinal("ExchangeOrderSideId"));
                strategyPrice = reader.GetDecimal(reader.GetOrdinal("StrategyPrice"));
                strategyId = reader.GetInt64(reader.GetOrdinal("StrategyId"));
                createDateUtc = reader.GetDateTime(reader.GetOrdinal("CreateDateUtc"));
                updateDateUtc = reader.GetDateTime(reader.GetOrdinal("UpdateDateUtc"));
                totalFillQty = reader.GetDecimal(reader.GetOrdinal("TotalFillQty"));
                totalFillPrice = reader.GetDecimal(reader.GetOrdinal("TotalFillPrice"));
            }

            var fills = await ReadFillsAsync(connection, orderId, cancellationToken);

            return new QueryOrder(
                persistedOrderId,
                orderStatus,
                clOrdId,
                orderIntentId,
                strategyOrderSide,
                exchangeOrderSide,
                strategyPrice,
                strategyId,
                createDateUtc,
                updateDateUtc,
                totalFillQty,
                totalFillPrice,
                fills);
        }
        catch (DbException exception)
        {
            return Errors.GetOrderFailed(exception.Message);
        }
    }

    private static async Task<IReadOnlyList<QueryFill>> ReadFillsAsync(
        MySqlConnection connection,
        long orderId,
        CancellationToken cancellationToken)
    {
        var fills = new List<QueryFill>();

        await using var command = connection.CreateCommand();
        command.CommandText = GetOrderFillsSql;
        command.CommandType = CommandType.Text;
        AddParameter(command, "@pOrderId", orderId, DbType.Int64);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            fills.Add(new QueryFill(
                reader.GetDecimal(reader.GetOrdinal("FillPx")),
                reader.GetDecimal(reader.GetOrdinal("FillQty")),
                reader.GetString(reader.GetOrdinal("ExecutionReportId"))));
        }

        return fills;
    }

    private static void AddParameter(
        DbCommand command,
        string parameterName,
        object value,
        DbType dbType)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = parameterName;
        parameter.Value = value;
        parameter.DbType = dbType;

        command.Parameters.Add(parameter);
    }
}
