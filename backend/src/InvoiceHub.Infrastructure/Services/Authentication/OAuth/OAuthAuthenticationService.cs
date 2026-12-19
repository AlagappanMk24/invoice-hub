using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Application.Models.Authentication;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using InvoiceHub.Infrastructure.Services.Authentication.Sessions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace InvoiceHub.Infrastructure.Services.Authentication.OAuth;

public sealed class OAuthAuthenticationService(
    InvoiceHubDbContext db,
    UserManager<ApplicationUser> userManager,
    IDataProtectionProvider protectionProvider,
    IAuthenticationSecurity security,
    IAuthenticationSessionFactory sessions,
    OAuthProviderGateway gateway,
    ILogger<OAuthAuthenticationService>logger) : IOAuthAuthenticationService
{
    private readonly IDataProtector _verifierProtector =
        protectionProvider.CreateProtector("InvoiceHub.Auth.OAuthVerifier.v1");

    public async Task<AuthOperation<OAuthStart>> BeginOAuthAsync(string provider, CancellationToken ct)
    {
        // STEP 1: Normalize the provider name (lowercase, trim).
        var normalized = OAuthProviderGateway.NormalizeProvider(provider);
        if (normalized.Length == 0)
            return AuthOperation<OAuthStart>.Failure(404, "That sign-in provider is not supported.");

        // STEP 2: Load provider settings (client ID, etc.).
        var settings = gateway.GetSettings(normalized);
        if (settings is null)
            return AuthOperation<OAuthStart>.Failure(503, "That sign-in provider is not configured.");

        // STEP 3: Generate the CSRF state token and PKCE verifier/challenge pair.
        var state = security.CreateOpaqueToken();
        var verifier = security.CreateOpaqueToken(64);

        // STEP 3a: PKCE challenge = Base64Url(SHA256(verifier)).
        var challenge = security.Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));

        var now = DateTime.UtcNow;

        // STEP 4: Persist the state record.
        //         - state is HASHED (never stored raw)
        //         - verifier is ENCRYPTED (never stored raw)
        db.AuthOAuthStates.Add(new AuthOAuthStateRecord
        {
            Id = Guid.NewGuid(),
            StateHash = security.HashToken(state),
            Provider = normalized,
            ProtectedCodeVerifier = _verifierProtector.Protect(verifier),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(10) // 10-minute window
        });
        await db.SaveChangesAsync(ct);

        // STEP 5: Build the provider's authorize URL query parameters.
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

        // STEP 6: Build the full URL.
        var endpoint = OAuthProviderGateway.GetAuthorizeEndpoint(normalized, settings);
        var url = $"{endpoint}?{string.Join('&', query.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"))}";

        // STEP 7: Return the URL — the client redirects the user's browser there.
        return AuthOperation<OAuthStart>.Success(new OAuthStart(url));
    }

    public async Task<AuthOperation<AuthSession>> CompleteOAuthAsync(
    string provider,
    OAuthExchangeRequest request,
    string? ipAddress,
    string? userAgent,
    CancellationToken ct)
    {
        // Step 1: Normalize the provider.
        var normalized = OAuthProviderGateway.NormalizeProvider(provider);
        if (normalized.Length == 0)
            return AuthOperation<AuthSession>.Failure(404, "That sign-in provider is not supported.");

        // Step 2: Hash the incoming state and find the state record.
        var stateHash = security.HashToken(request.State);
        var stateRecord = await db.AuthOAuthStates.SingleOrDefaultAsync(
            x => x.StateHash == stateHash && x.Provider == normalized, ct);

        var now = DateTime.UtcNow;

        // Step 3: Validate state — must exist, not consumed, not expired.
        if (stateRecord is null || stateRecord.ConsumedAtUtc is not null || stateRecord.ExpiresAtUtc <= now)
            return AuthOperation<AuthSession>.Failure(400, "The provider sign-in has expired. Start again.");

        // Step 4: Consume the state BEFORE exchanging the code.
        //         This prevents an authorization code from being replayed.
        stateRecord.ConsumedAtUtc = now;
        await db.SaveChangesAsync(ct);

        // Step 5: Load provider settings.
        var settings = gateway.GetSettings(normalized);
        if (settings is null)
            return AuthOperation<AuthSession>.Failure(503, "That sign-in provider is not configured.");

        // Step 6: Unprotect the PKCE verifier and exchange the authorization code for an identity.
        var verifier = _verifierProtector.Unprotect(stateRecord.ProtectedCodeVerifier);
        var identity = await gateway.ExchangeCodeAsync(normalized, settings, request.Code, verifier, ct);

        // Step 7: Require a verified email + subject from the provider.
        if (identity is null || !identity.EmailVerified ||
            string.IsNullOrWhiteSpace(identity.Email) ||
            string.IsNullOrWhiteSpace(identity.Subject))
        {
            // DEBUG: log what we actually received
            logger.LogWarning(
                "OAuth identity rejected. Email={Email}, EmailVerified={EmailVerified}, Subject={Subject}, Provider={Provider}",
                identity?.Email, identity?.EmailVerified, identity?.Subject, normalized);
            return AuthOperation<AuthSession>.Failure(401, "The provider did not return a verified email address.");
        }

        // Step 8: Try to find the user:
        //         First by provider login link (preferred),
        //         Then by email (account linking).
        var normalizedEmail = security.NormalizeEmail(identity.Email);
        var loginInfo = new UserLoginInfo(normalized, identity.Subject, normalized);

        var user = await userManager.FindByLoginAsync(normalized, identity.Subject)
            ?? await db.Users.SingleOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail, ct);

        // Step 9: If no user exists, prepare a new one (created inside the transaction).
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
                EmailConfirmed = true, // provider already verified it
                SecurityStamp = Guid.NewGuid().ToString(),
                FullName = string.IsNullOrWhiteSpace(identity.Name) ? identity.Email.Trim() : identity.Name.Trim(),
                CreatedDate = now
            };
            logger.LogInformation("Creating new OAuth user. Email={Email}, NormalizedEmail={NormEmail}, UserName={UserName}", user.Email, user.NormalizedEmail, user.UserName);
        }
        else if (user.IsDisabled)
        {
            return AuthOperation<AuthSession>.Failure(403, "This account is not available. Contact support.");
        }

        // Step 10: Start a transaction for user creation + login linking + session creation.
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        // Step 10a: Create the user if new.
        if (isNewUser)
        {
            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                await tx.RollbackAsync(ct);
                return AuthOperation<AuthSession>.Failure(409, "This provider account could not be linked. Sign in with your email or try again.");
            }

            var addRoleResult = await userManager.AddToRoleAsync(user, "User");
            if (!addRoleResult.Succeeded)
            {
                await tx.RollbackAsync(ct);
                return AuthOperation<AuthSession>.Failure(409, "This provider account could not be linked. Sign in with your email or try again.");
            }
        }

        // Step 10b: Link the provider login if not already linked.
        var existingLogins = await userManager.GetLoginsAsync(user);
        if (!existingLogins.Any(l => l.LoginProvider == normalized && l.ProviderKey == identity.Subject))
        {
            var addLoginResult = await userManager.AddLoginAsync(user, loginInfo);
            if (!addLoginResult.Succeeded)
            {
                await tx.RollbackAsync(ct);
                return AuthOperation<AuthSession>.Failure(409, "This provider account could not be linked. Sign in with your email or try again.");
            }
        }

        // Step 10c: Create the session record (reads roles from AspNetUserRoles).
        var session = await sessions.CreateAsync(user, ipAddress, userAgent, ct);
        db.AuthSessions.Add(session.Record);

        // Step 10d: Save + commit. Rollback on DB error.
        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync(ct);
            return AuthOperation<AuthSession>.Failure(409, "This provider account could not be linked. Sign in with your email or try again.");
        }

        // Step 11: Return the session to the controller.
        return AuthOperation<AuthSession>.Success(session.Session);
    }
}