using InvoiceHub.Domain.Entities.Identity;

namespace InvoiceHub.Infrastructure.Services.Authentication.Sessions;

public interface IAuthenticationSessionFactory
{
    Task<AuthSessionGrant> CreateAsync(
        ApplicationUser user,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken = default);
}