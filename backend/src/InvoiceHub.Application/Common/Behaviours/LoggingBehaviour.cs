// LoggingBehavior.cs
using InvoiceHub.Application.Common.Base;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InvoiceHub.Application.Common.Behaviours;

/// <summary>
/// Pipeline behavior for logging requests and responses
/// </summary>
public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseRequest<TResponse>
    where TResponse : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("Processing request: {RequestName}", requestName);

        // Log context before injection
        if (request is IBaseRequest<TResponse> baseRequest)
        {
            _logger.LogInformation("Request Context before injection: {Context}",
                baseRequest.Context?.ToString() ?? "NULL");
        }

        try
        {
            var response = await next();

            _logger.LogInformation("Request {RequestName} completed successfully", requestName);

            // Log context after injection (should be set by ContextInjectionBehavior)
            if (request is IBaseRequest<TResponse> baseRequestAfter)
            {
                _logger.LogInformation("Request Context after injection: {Context}",
                    baseRequestAfter.Context?.ToString() ?? "NULL");
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Request {RequestName} failed", requestName);
            throw;
        }
    }
}