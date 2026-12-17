using System.Security.Claims;
using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.Common.Models;
using Microsoft.AspNetCore.Http;

namespace InvoiceHub.Infrastructure.Services.Authentication.Sessions;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public OperationContext GetCurrentContext()
    {
        var httpContext = httpContextAccessor.HttpContext
            ?? throw new UnauthorizedAccessException("No active HTTP context is available.");

        var userIdValue = httpContext.User.FindFirst("sub")?.Value
            ?? httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId) || userId == Guid.Empty)
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var companyId = TryParseNullableGuid(httpContext.User.FindFirst("company_id")?.Value);
        var customerId = TryParseNullableGuid(httpContext.User.FindFirst("customer_id")?.Value);
        var isSuperAdmin = string.Equals(
            httpContext.User.FindFirst("is_super_admin")?.Value,
            "true",
            StringComparison.OrdinalIgnoreCase);

        var roles = httpContext.User
            .FindAll(ClaimTypes.Role)
            .Concat(httpContext.User.FindAll("role"))
            .Select(claim => claim.Value)
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new OperationContext(userId, companyId, customerId, isSuperAdmin, roles);
    }

    private static Guid? TryParseNullableGuid(string? rawValue) =>
        Guid.TryParse(rawValue, out var parsedGuid) && parsedGuid != Guid.Empty
            ? parsedGuid
            : null;
}