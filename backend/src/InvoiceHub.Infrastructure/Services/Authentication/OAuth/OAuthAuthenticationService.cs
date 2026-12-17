using System.Security.Cryptography;
using System.Text;
using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using InvoiceHub.Infrastructure.Services.Authentication.Sessions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InvoiceHub.Infrastructure.Services.Authentication.OAuth;

public sealed class OAuthAuthenticationService(
    InvoiceHubDbContext db,
    UserManager<ApplicationUser> userManager,
    IDataProtectionProvider protectionProvider,
    IAuthenticationSecurity security,
    IAuthenticationSessionFactory sessions,
    OAuthProviderGateway gateway) : IOAuthAuthenticationService
{
    private readonly IDataProtector _verifierProtector =
        protectionProvider.CreateProtector("InvoiceHub.Auth.OAuthVerifier.v1");

    public async Task<AuthOperation<OAuthStart>> BeginOAuthAsync(string provider, CancellationToken ct)
    {
        var normalized = OAuthProviderGateway.NormalizeProvider(provider);
        if (normalized.Length == 0)
            return AuthOperation<OAuthStart>.Failure(StatusCodes.Status404NotFound, "That sign-in provider is not supported.");

        var settings = gateway.GetSettings(normalized);
        if (settings is null)
            return AuthOperation<OAuthStart>.Failure(StatusCodes.Status503ServiceUnavailable, "That sign-in provider is not configured.");

        var state = security.CreateOpaqueToken();
        var verifier = security.CreateOpaqueToken(64);
        var challenge = security.Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
        var now = DateTime.UtcNow;

        db.AuthOAuthStates.Add(new AuthOAuthStateRecord
        {
            Id = Guid.NewGuid(),
            StateHash = security.HashToken(state),
            Provider = normalized,
            ProtectedCodeVerifier = _verifierProtector.Protect(verifier),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(10)
        });
        await db.SaveChangesAsync(ct);

        var query = new Dictionary<string, string>
        {
            ["client_id"] = settings.ClientId,
            ["redirect_uri"] = gateway.GetRedirectUri(),
            ["response_type"] = "code",
            ["scope"] = OAuthProviderGateway.GetScopes(normalized),
            ["state"] = state,
            ["code_challenge"] = challenge,
            ["code_challenge_method"] = "S256"
        };
        if (normalized == "google") query["access_type"] = "online";

        var endpoint = OAuthProviderGateway.GetAuthorizeEndpoint(normalized, settings);
        var url = $"{endpoint}?{string.Join('&', query.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"))}";
        return AuthOperation<OAuthStart>.Success(new OAuthStart(url));
    }

    public async Task<AuthOperation<AuthSession>> CompleteOAuthAsync(
        string provider,
        OAuthExchangeRequest request,
        string? ipAddress,
        string? userAgent,
        CancellationToken ct)
    {
        var normalized = OAuthProviderGateway.NormalizeProvider(provider);
        if (normalized.Length == 0)
            return AuthOperation<AuthSession>.Failure(StatusCodes.Status404NotFound, "That sign-in provider is not supported.");

        var stateHash = security.HashToken(request.State);
        var stateRecord = await db.AuthOAuthStates.SingleOrDefaultAsync(
            x => x.StateHash == stateHash && x.Provider == normalized, ct);

        var now = DateTime.UtcNow;
        if (stateRecord is null || stateRecord.ConsumedAtUtc is not null || stateRecord.ExpiresAtUtc <= now)
            return AuthOperation<AuthSession>.Failure(StatusCodes.Status400BadRequest, "The provider sign-in has expired. Start again.");

        // Consume state before exchanging code so an authorization code cannot be replayed.
        stateRecord.ConsumedAtUtc = now;
        await db.SaveChangesAsync(ct);

        var settings = gateway.GetSettings(normalized);
        if (settings is null)
            return AuthOperation<AuthSession>.Failure(StatusCodes.Status503ServiceUnavailable, "That sign-in provider is not configured.");

        var verifier = _verifierProtector.Unprotect(stateRecord.ProtectedCodeVerifier);
        var identity = await gateway.ExchangeCodeAsync(normalized, settings, request.Code, verifier, ct);
        if (identity is null || !identity.EmailVerified || string.IsNullOrWhiteSpace(identity.Email) || string.IsNullOrWhiteSpace(identity.Subject))
            return AuthOperation<AuthSession>.Failure(StatusCodes.Status401Unauthorized, "The provider did not return a verified email address.");

        var normalizedEmail = security.NormalizeEmail(identity.Email);
        var loginInfo = new UserLoginInfo(normalized, identity.Subject, normalized);

        var user = await userManager.FindByLoginAsync(normalized, identity.Subject)
            ?? await db.Users.SingleOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail, ct);

        var isNewUser = false;
        if (user is null)
        {
            isNewUser = true;
            user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = normalizedEmail,
                NormalizedUserName = normalizedEmail,
                Email = identity.Email.Trim(),
                NormalizedEmail = normalizedEmail,
                EmailConfirmed = true,
                FullName = string.IsNullOrWhiteSpace(identity.Name) ? identity.Email.Trim() : identity.Name.Trim(),
                Role = "User",
                CreatedDate = now
            };
        }
        else if (user.IsDisabled)
        {
            return AuthOperation<AuthSession>.Failure(StatusCodes.Status403Forbidden, "This account is not available. Contact support.");
        }

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        if (isNewUser)
        {
            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                await tx.RollbackAsync(ct);
                return AuthOperation<AuthSession>.Failure(StatusCodes.Status409Conflict, "This provider account could not be linked. Sign in with your email or try again.");
            }
        }

        var existingLogins = await userManager.GetLoginsAsync(user);
        if (!existingLogins.Any(l => l.LoginProvider == normalized && l.ProviderKey == identity.Subject))
        {
            var addLoginResult = await userManager.AddLoginAsync(user, loginInfo);
            if (!addLoginResult.Succeeded)
            {
                await tx.RollbackAsync(ct);
                return AuthOperation<AuthSession>.Failure(StatusCodes.Status409Conflict, "This provider account could not be linked. Sign in with your email or try again.");
            }
        }

        var session = sessions.Create(user, ipAddress, userAgent);
        db.AuthSessions.Add(session.Record);

        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync(ct);
            return AuthOperation<AuthSession>.Failure(StatusCodes.Status409Conflict, "This provider account could not be linked. Sign in with your email or try again.");
        }

        return AuthOperation<AuthSession>.Success(session.Session);
    }
}