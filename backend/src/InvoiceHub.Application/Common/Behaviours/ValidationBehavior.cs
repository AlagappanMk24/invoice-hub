using FluentValidation;
using InvoiceHub.Application.Common.Base;
using InvoiceHub.Application.Common.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InvoiceHub.Application.Common.Behaviours;

/// <summary>
/// Pipeline behavior for automatic FluentValidation execution before MediatR handlers.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators,
    ILogger<ValidationBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseRequest<TResponse>
    where TResponse : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next(cancellationToken);
        }

        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count == 0)
        {
            return await next(cancellationToken);
        }

        var errorSummary = string.Join(", ", failures.Select(failure => failure.ErrorMessage));
        logger.LogWarning(
            "Validation failed for {RequestType}: {Errors}",
            typeof(TRequest).Name,
            errorSummary);

        var responseType = typeof(TResponse);
        if (responseType.IsGenericType &&
            responseType.GetGenericTypeDefinition() == typeof(OperationResult<>))
        {
            var innerResultType = responseType.GetGenericArguments()[0];
            var closedOperationResultType = typeof(OperationResult<>).MakeGenericType(innerResultType);
            var failureMethod = closedOperationResultType.GetMethod(
                nameof(OperationResult<object>.FailureResult),
                [typeof(string)]);

            if (failureMethod?.Invoke(null, [errorSummary]) is TResponse failureResponse)
            {
                return failureResponse;
            }
        }

        throw new ValidationException(failures);
    }
}