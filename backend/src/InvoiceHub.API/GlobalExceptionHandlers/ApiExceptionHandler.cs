using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InvoiceHub.Application.Common;

namespace InvoiceHub.API.GlobalExceptionHandlers;

public sealed class ApiExceptionHandler(IProblemDetailsService problemDetails, ILogger<ApiExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(
             exception,
             "Unhandled API exception on {Method} {Path} (TraceId: {TraceId})",
             context.Request.Method,
             context.Request.Path,
             context.TraceIdentifier);

        var status = exception is ArgumentException
            ? StatusCodes.Status400BadRequest
            : StatusCodes.Status500InternalServerError;

        context.Response.StatusCode = status;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = status == StatusCodes.Status400BadRequest ? "Invalid request" : "Request failed",
                Detail = status == StatusCodes.Status400BadRequest
                    ? exception.Message
                    : "The server could not complete the request.",
                Extensions = new Dictionary<string, object?>
                {
                    ["traceId"] = context.TraceIdentifier
                }
            },
        });
    }
}