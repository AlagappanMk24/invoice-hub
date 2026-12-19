using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Application.Models.Authentication;

namespace InvoiceHub.Application.Abstractions.Services.Authentication;

public interface IAuthenticationService
{
    Task<AuthOperation<AuthUserInfo>> RegisterAsync(RegisterAuthRequest request, CancellationToken cancellationToken);

    Task<AuthOperation<LoginChallenge>> LoginAsync(LoginAuthRequest request, string? ipAddress, CancellationToken cancellationToken);

    Task<AuthOperation<AuthSession>> RefreshAsync(string refreshToken, string? ipAddress, string? userAgent, CancellationToken cancellationToken);

    Task LogoutAsync(string? refreshToken, string? accessToken, CancellationToken cancellationToken);
    
    Task<AuthUserInfo?> ValidateAccessTokenAsync(string token, CancellationToken cancellationToken);
}