using InvoiceHub.Application.Models.Authentication;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace InvoiceHub.Infrastructure.Services.Authentication.Sessions;

public sealed class AuthenticationSessionFactory(
    IAuthenticationSecurity authenticationSecurity,
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration) : IAuthenticationSessionFactory
{
    private const int RefreshTokenByteLength = 48;
    private const int MaxUserAgentLength = 512;
    private const string DefaultRoleName = "User";

    private const int DefaultAccessTokenMinutes = 10;
    private const int MinAccessTokenMinutes = 3;
    private const int MaxAccessTokenMinutes = 30;

    private const int DefaultRefreshTokenDays = 14;
    private const int MinRefreshTokenDays = 1;
    private const int MaxRefreshTokenDays = 60;

    public async Task<AuthSessionGrant> CreateAsync(
          ApplicationUser user,
          string? ipAddress,
          string? userAgent,
          CancellationToken cancellationToken = default)
    {
        var currentTimeUtc = DateTime.UtcNow;

        var rawAccessToken = authenticationSecurity.CreateOpaqueToken();
        var rawRefreshToken = authenticationSecurity.CreateOpaqueToken(RefreshTokenByteLength);

        var accessTokenMinutes = GetClampedInt(
            "Authentication:AccessTokenMinutes",
            DefaultAccessTokenMinutes,
            MinAccessTokenMinutes,
            MaxAccessTokenMinutes);

        var refreshTokenDays = GetClampedInt(
            "Authentication:RefreshTokenDays",
            DefaultRefreshTokenDays,
            MinRefreshTokenDays,
            MaxRefreshTokenDays);

        var accessExpiresAtUtc = currentTimeUtc.AddMinutes(accessTokenMinutes);
        var refreshExpiresAtUtc = currentTimeUtc.AddDays(refreshTokenDays);

        var truncatedUserAgent = string.IsNullOrEmpty(userAgent)
            ? null
            : userAgent[..Math.Min(userAgent.Length, MaxUserAgentLength)];

        var sessionRecord = new AuthSessionRecord
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            AccessTokenHash = authenticationSecurity.HashToken(rawAccessToken),
            RefreshTokenHash = authenticationSecurity.HashToken(rawRefreshToken),
            CreatedAtUtc = currentTimeUtc,
            AccessExpiresAtUtc = accessExpiresAtUtc,
            RefreshExpiresAtUtc = refreshExpiresAtUtc,
            CreatedIpAddress = ipAddress,
            UserAgent = truncatedUserAgent
        };

        var roles = RoleResolver.NormalizeRoles(await userManager.GetRolesAsync(user), DefaultRoleName);
        var primaryRole = RoleResolver.GetPrimaryRole(roles, DefaultRoleName);

        var userInfo = new AuthUserInfo(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName ?? string.Empty,
            primaryRole,
            roles);

        var authSession = new AuthSession(
            rawAccessToken,
            accessExpiresAtUtc,
            rawRefreshToken,
            refreshExpiresAtUtc,
            userInfo);

        return new AuthSessionGrant(authSession, sessionRecord);
    }

    private int GetClampedInt(string configKey, int fallback, int minimum, int maximum)
    {
        var rawValue = configuration[configKey];
        var parsedValue = int.TryParse(rawValue, out var configuredValue) ? configuredValue : fallback;
        return Math.Clamp(parsedValue, minimum, maximum);
    }
}