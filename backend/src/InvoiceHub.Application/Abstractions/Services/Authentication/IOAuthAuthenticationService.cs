using InvoiceHub.Application.DTOs.Authentication.Requests;

namespace InvoiceHub.Application.Abstractions.Services.Authentication;

public interface IOAuthAuthenticationService
{
    Task<AuthOperation<OAuthStart>> BeginOAuthAsync(
        string provider,
        CancellationToken cancellationToken);

    Task<AuthOperation<AuthSession>> CompleteOAuthAsync(
        string provider,
        OAuthExchangeRequest request,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken);
}