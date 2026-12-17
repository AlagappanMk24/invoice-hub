using System.Reflection;
using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.Common.Base;
using InvoiceHub.Application.Common.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InvoiceHub.Application.Common.Behaviours;

/// <summary>
/// Pipeline behavior that automatically injects the <see cref="OperationContext"/> into requests.
/// </summary>
public sealed class ContextInjectionBehavior<TRequest, TResponse>(
    ICurrentUserService currentUserService,
    ILogger<ContextInjectionBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : notnull
{
    private static readonly PropertyInfo? ContextProperty = typeof(TRequest).GetProperty(
        nameof(IBaseRequest<TResponse>.Context),
        typeof(OperationContext));

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (ContextProperty is not { CanWrite: true })
        {
            return await next(cancellationToken);
        }

        if (ContextProperty.GetValue(request) is null)
        {
            try
            {
                var currentContext = currentUserService.GetCurrentContext();
                ContextProperty.SetValue(request, currentContext);

                logger.LogInformation(
                    "Injected OperationContext for {RequestType}",
                    typeof(TRequest).Name);
            }
            catch (UnauthorizedAccessException exception)
            {
                logger.LogWarning(
                    exception,
                    "Unauthorized access while injecting context for {RequestType}",
                    typeof(TRequest).Name);
                throw;
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Failed to inject OperationContext for {RequestType}",
                    typeof(TRequest).Name);
                throw;
            }
        }

        return await next(cancellationToken);
    }
}