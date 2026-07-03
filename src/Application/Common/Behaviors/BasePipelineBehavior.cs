using System.Diagnostics;
using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using PinPredict.Oms.Application.Common.Commands;

namespace PinPredict.Oms.Application.Common.Behaviors;

public sealed class BasePipelineBehavior<TRequest, TResponse>(
    ILogger<BasePipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseCommand
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var commandName = typeof(TRequest).Name;
        BasePipelineMetrics.CommandStarted(commandName);
        var stopwatch = Stopwatch.StartNew();

        logger.LogInformation(
            "Handling command {CommandName} with command id {CommandId}",
            commandName,
            request.CommandId);

        try
        {
            var response = await next();

            stopwatch.Stop();
            BasePipelineMetrics.CommandCompleted(commandName, stopwatch.Elapsed.TotalMilliseconds);

            logger.LogInformation(
                "Handled command {CommandName} with command id {CommandId} in {ElapsedMilliseconds}ms",
                commandName,
                request.CommandId,
                stopwatch.Elapsed.TotalMilliseconds);

            return response;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            stopwatch.Stop();
            BasePipelineMetrics.CommandCanceled(commandName, stopwatch.Elapsed.TotalMilliseconds);

            logger.LogWarning(
                "Command {CommandName} with command id {CommandId} was canceled after {ElapsedMilliseconds}ms",
                commandName,
                request.CommandId,
                stopwatch.Elapsed.TotalMilliseconds);

            throw;
        }
        catch (Exception exception)
        {
            stopwatch.Stop();
            BasePipelineMetrics.CommandFailed(commandName, stopwatch.Elapsed.TotalMilliseconds);

            logger.LogError(
                exception,
                "Command {CommandName} with command id {CommandId} failed after {ElapsedMilliseconds}ms",
                commandName,
                request.CommandId,
                stopwatch.Elapsed.TotalMilliseconds);

            if (TryCreateUnexpectedErrorResponse(exception, out TResponse response))
            {
                return response;
            }

            throw;
        }
    }

    private static bool TryCreateUnexpectedErrorResponse(Exception exception, out TResponse response)
    {
        if (!IsErrorOrResponse(typeof(TResponse)))
        {
            response = default!;
            return false;
        }

        var error = Error.Unexpected(
            code: "Application.UnhandledException",
            description: exception.Message);

        response = (TResponse)(dynamic)error;
        return true;
    }

    private static bool IsErrorOrResponse(Type responseType)
    {
        return responseType.IsGenericType &&
            responseType.GetGenericTypeDefinition() == typeof(ErrorOr<>);
    }
}
