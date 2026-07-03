using ErrorOr;
using FluentValidation;
using MediatR;
using PinPredict.Oms.Application.Common.Commands;

namespace PinPredict.Oms.Application.Common.Behaviors;

public sealed class ValidationPipelineBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseCommand
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validatorList = validators.ToArray();
        if (validatorList.Length == 0)
        {
            return await next();
        }

        var validationContext = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(
            validatorList.Select(validator =>
                validator.ValidateAsync(validationContext, cancellationToken)));
        var errors = validationResults
            .SelectMany(validationResult => validationResult.Errors)
            .Where(validationFailure => validationFailure is not null)
            .Select(validationFailure => Error.Validation(
                code: validationFailure.ErrorCode,
                description: validationFailure.ErrorMessage))
            .ToList();

        if (errors.Count == 0)
        {
            return await next();
        }

        if (TryCreateValidationErrorResponse(errors, out TResponse response))
        {
            return response;
        }

        throw new ValidationException(validationResults.SelectMany(result => result.Errors));
    }

    private static bool TryCreateValidationErrorResponse(
        List<Error> errors,
        out TResponse response)
    {
        if (!IsErrorOrResponse(typeof(TResponse)))
        {
            response = default!;
            return false;
        }

        response = (TResponse)(dynamic)errors;
        return true;
    }

    private static bool IsErrorOrResponse(Type responseType)
    {
        return responseType.IsGenericType &&
            responseType.GetGenericTypeDefinition() == typeof(ErrorOr<>);
    }
}
