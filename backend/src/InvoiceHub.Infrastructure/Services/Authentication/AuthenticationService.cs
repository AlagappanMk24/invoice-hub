using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Application.Models.Authentication;
using InvoiceHub.Domain.Entities.Companies;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using InvoiceHub.Infrastructure.Services.Authentication.Sessions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed class AuthenticationService(
    InvoiceHubDbContext dbContext,
    IAuthenticationSecurity authenticationSecurity,
    IOtpVerificationService otpVerificationService,
    IAuthenticationSessionFactory sessionFactory,
    UserManager<ApplicationUser> userManager,
    ILogger<AuthenticationService> logger) : IAuthenticationService
{
    private const int UniqueConstraintViolationNumber = 2601;
    private const int UniqueKeyViolationNumber = 2627;
    private const string DefaultRoleName = "User";

    private readonly string _dummyPasswordHash =
        authenticationSecurity.HashPassword("invoice-hub-invalid-user-password");

    public async Task<AuthOperation<AuthUserInfo>> RegisterAsync(
        RegisterAuthRequest request,
        CancellationToken cancellationToken)
    {
        // Step 1: Trim and normalize the email for consistent lookup and uniqueness checks.
        var trimmedEmail = request.Email.Trim();
        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);
        var currentTimeUtc = DateTime.UtcNow;

        // Step 2: Create the new user entity with a hashed password (never plain text).
        var newUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = normalizedEmail,
            NormalizedUserName = normalizedEmail,
            Email = trimmedEmail,
            NormalizedEmail = normalizedEmail,
            FullName = request.FullName.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            PasswordHash = authenticationSecurity.HashPassword(request.Password),
            SecurityStamp = Guid.NewGuid().ToString("N"),
            ConcurrencyStamp = Guid.NewGuid().ToString("N"),
            CreatedDate = currentTimeUtc
        };

        // Step 3: Add the entity to the EF Core change tracker.
        dbContext.Users.Add(newUser);

        // Step 4: Try to save to the database.
        //         If the email already exists, SQL Server throws a unique-constraint error.
        //         We CATCH and SWALLOW it — never reveal whether the email is registered.
        var created = false;
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            created = true;
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            // Step 4a: Remove the failed entity from the tracker so the context stays clean.
            dbContext.Entry(newUser).State = EntityState.Detached;
            // NOTE: No error returned — this is intentional (anti-enumeration).
        }

        if (created)
        {
            // Assign default role in AspNetUserRoles.
            var roleResult = await userManager.AddToRoleAsync(newUser, DefaultRoleName);
            if (!roleResult.Succeeded)
            {
                logger.LogWarning(
                    "Failed to assign default role {Role} to user {UserId}",
                    DefaultRoleName,
                    newUser.Id);
            }
        }
        // Step 5: Return a GENERIC success response with an empty user object.
        //         The client cannot tell if the account was actually created.
        //   In short: no duplicate is created in the database, no error screen is shown, and without revealing that the email is already registered,
        //   the user is redirected to the login page.
        var responseUser = new AuthUserInfo(
           Guid.Empty,
           string.Empty,
           string.Empty,
           DefaultRoleName,
           [DefaultRoleName]);

        return AuthOperation<AuthUserInfo>.Success(
            responseUser,
            StatusCodes.Status200OK,
            "If this address can be registered, the account is ready. Try signing in or use password recovery.");
    }

    public async Task<AuthOperation<LoginChallenge>> LoginAsync(
        LoginAuthRequest request,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        // Step 1: Normalize the email (trim + uppercase).
        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);

        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.NormalizedEmail == normalizedEmail,
            cancellationToken);

        // Step 2: Choose which hash to verify against.
        //         If user exists → use their real hash.
        //         If user doesn't exist → use the DUMMY hash.
        //         WHY? So the response time is the same whether the email exists or not.
        var hashToVerify = user?.PasswordHash ?? _dummyPasswordHash;

        // Step 3: Verify the password against the chosen hash.
        //         Uses constant-time comparison internally.
        var isPasswordValid = authenticationSecurity.VerifyPassword(request.Password, hashToVerify);

        // Step 4: Check all failure conditions together:
        //         - user not found
        //         - user is disabled
        //         - password is wrong
        //         All return the SAME generic 401 message (no information leak).
        if (user is null || user.IsDisabled || !isPasswordValid)
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status401Unauthorized,
                "Email or password is incorrect.");
        }

        // Step 5: First factor passed — create a 2FA OTP challenge and email the verification code.
        return await otpVerificationService.CreateChallengeAsync(
            user.Email,
            user.Id,
            ipAddress,
            cancellationToken);
    }

    public async Task<AuthOperation<AuthSession>> RefreshAsync(string refreshToken, string? ipAddress, string? userAgent, CancellationToken ct)
    {
        // Step 1: Empty token → reject immediately.
        if (string.IsNullOrWhiteSpace(refreshToken))
            return AuthOperation<AuthSession>.Failure(401, "Your session has expired. Sign in again.");

        // Step 2: Hash the incoming token (tokens are never stored in plain text).
        var refreshTokenHash = authenticationSecurity.HashToken(refreshToken);

        // Step 3: Find the session record matching this hash.
        var existingSession = await dbContext.AuthSessions.SingleOrDefaultAsync(
            session => session.RefreshTokenHash == refreshTokenHash,
            ct);

        var currentTimeUtc = DateTime.UtcNow;

        // Step 4: No session → reject.
        if (existingSession is null)
            return AuthOperation<AuthSession>.Failure(401, "Your session has expired. Sign in again.");

        // Step 5: REUSE DETECTION — if the session was already revoked, someone is replaying an old token.
        if (existingSession.RevokedAtUtc is not null)
        {
            // Step 5a: Assume compromise → revoke ALL active sessions for this user.
            var activeSessions = await dbContext.AuthSessions
                .Where(s => s.UserId == existingSession.UserId && s.RevokedAtUtc == null)
                .ToListAsync(ct);

            foreach (var activeSession in activeSessions)
                activeSession.RevokedAtUtc = currentTimeUtc;

            await dbContext.SaveChangesAsync(ct);

            // Step 5b: Log the warning.
            logger.LogWarning("Detected reuse of a rotated refresh token for account {AccountId}", existingSession.UserId);

            return AuthOperation<AuthSession>.Failure(401, "This session is no longer valid. Sign in again.");
        }

        // Step 6: Expired session → revoke and reject.
        if (existingSession.RefreshExpiresAtUtc <= currentTimeUtc)
        {
            existingSession.RevokedAtUtc = currentTimeUtc;
            await dbContext.SaveChangesAsync(ct);
            return AuthOperation<AuthSession>.Failure(401, "Your session has expired. Sign in again.");
        }

        // Step 7: Load the user; if disabled/deleted → reject.
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == existingSession.UserId && !candidate.IsDisabled,
            ct);

        if (user is null)
            return AuthOperation<AuthSession>.Failure(401, "Your session is no longer valid.");

        // Step 8: Start a transaction to atomically rotate.
        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

        // Step 8a: Create a NEW session (new access token + new refresh token).
        var rotatedSession = await sessionFactory.CreateAsync(user, ipAddress, userAgent, ct);

        // Step 8b: Mark the OLD session revoked + link it to the new one (audit chain).
        existingSession.RevokedAtUtc = currentTimeUtc;
        existingSession.ReplacedBySessionId = rotatedSession.Record.Id;

        // Step 8c: Add the new session record.
        dbContext.AuthSessions.Add(rotatedSession.Record);

        // Step 8d: Save + commit.
        await dbContext.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        // Step 9: Return the new session.
        return AuthOperation<AuthSession>.Success(rotatedSession.Session);
    }
    public async Task LogoutAsync(string? refreshToken, string? accessToken, CancellationToken ct)
    {
        // 1: Collect non-empty token hashes from both refresh and access tokens.
        var tokenHashes = new[] { refreshToken, accessToken }
            .Where(token => !string.IsNullOrWhiteSpace(token))
            .Select(token => authenticationSecurity.HashToken(token!))
            .Distinct()
            .ToArray();

        // 2: If no tokens provided → nothing to revoke.
        if (tokenHashes.Length == 0) return;

        // 3: Find all active sessions matching either token hash.
        var currentTimeUtc = DateTime.UtcNow;
        var matchingSessions = await dbContext.AuthSessions
            .Where(session => session.RevokedAtUtc == null &&
                (tokenHashes.Contains(session.RefreshTokenHash) || tokenHashes.Contains(session.AccessTokenHash)))
            .ToListAsync(ct);

        // 4: Mark each matching session as revoked.
        foreach (var session in matchingSessions)
            session.RevokedAtUtc = currentTimeUtc;

        // 5: Persist the revocations.
        await dbContext.SaveChangesAsync(ct);
    }
    public async Task<AuthUserInfo?> ValidateAccessTokenAsync(string token, CancellationToken ct)
    {
        // STEP 1: Hash the incoming access token.
        var accessTokenHash = authenticationSecurity.HashToken(token);
        var currentTimeUtc = DateTime.UtcNow;

        // STEP 2: Find an active session whose access token hash matches and hasn't expired. 
        var session = await dbContext.AuthSessions
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.AccessTokenHash == accessTokenHash &&
                        item.RevokedAtUtc == null &&
                        item.AccessExpiresAtUtc > currentTimeUtc,
                ct);

        // STEP 3: No matching session → token invalid.
        if (session is null) return null;

        // STEP 4: Load the user; if disabled → invalid.
        var user = await dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                candidate => candidate.Id == session.UserId && !candidate.IsDisabled,
                ct);

        if (user is null) return null;

        var roles = RoleResolver.NormalizeRoles(await userManager.GetRolesAsync(user), DefaultRoleName);
        var primaryRole = RoleResolver.GetPrimaryRole(roles, DefaultRoleName);

        // STEP 5: Return user info (becomes the ClaimsPrincipal).
        return new AuthUserInfo(
         user.Id,
         user.Email ?? string.Empty,
         user.FullName ?? string.Empty,
         primaryRole,
         roles);
    }
    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.GetBaseException() is SqlException sqlException &&
        sqlException.Number is UniqueConstraintViolationNumber or UniqueKeyViolationNumber;
}

/*
Timing comparison for _dummyPasswordHash:

Without _dummyPasswordHash:

Request 1: alice @company.com + wrong password

-> User found in DB
-> Runs slow password verification (~200 ms)
-> Returns 401 "Email or password is incorrect."
-> Total time: ~205 ms

Request 2: nobody @company.com + any password
-> User is null in DB
-> Skips password verification (0 ms)
-> Returns 401 "Email or password is incorrect."
-> Total time: ~5 ms

With _dummyPasswordHash(Consistent Timing)

Request 1: alice @company.com + wrong password
-> User found -> verifies against Alice's real hash (~200 ms)
-> Returns 401 "Email or password is incorrect."
-> Total time: ~205 ms

Request 2: nobody @company.com + any password
-> User is null -> verifies against _dummyPasswordHash (~200 ms)
-> Fails verification and returns 401 "Email or password is incorrect."
-> Total time: ~205 ms
*/
