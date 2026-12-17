namespace InvoiceHub.API.Middlewares;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers.TryGetValue("X-Correlation-ID", out var supplied)
            && Guid.TryParse(supplied, out var parsed)
            ? parsed.ToString()
            : Guid.NewGuid().ToString();
        context.TraceIdentifier = correlationId;
        context.Response.Headers["X-Correlation-ID"] = correlationId;
        await next(context);
    }
}