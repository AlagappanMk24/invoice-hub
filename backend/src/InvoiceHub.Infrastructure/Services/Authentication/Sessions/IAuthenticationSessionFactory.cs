using InvoiceHub.Domain.Entities.Identity;

namespace InvoiceHub.Infrastructure.Services.Authentication.Sessions;

public interface IAuthenticationSessionFactory
{
    AuthSessionGrant Create(ApplicationUser user, string? ipAddress, string? userAgent);
}
