using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using InvoiceHub.Infrastructure.Services.Authentication.Sessions;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed class AuthenticationService(
    InvoiceHubDbContext dbContext,
    IAuthenticationSecurity authenticationSecurity,
    IOtpVerificationService otpVerificationService,
    IAuthenticationSessionFactory sessionFactory,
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
        var trimmedEmail = request.Email.Trim();
        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);
        var currentTimeUtc = DateTime.UtcNow;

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
            Role = DefaultRoleName,
            CreatedDate = currentTimeUtc
        };

        dbContext.Users.Add(newUser);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            dbContext.Entry(newUser).State = EntityState.Detached;
        }

        var responseUser = new AuthUserInfo(Guid.Empty, string.Empty, string.Empty, DefaultRoleName);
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
        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.NormalizedEmail == normalizedEmail,
            cancellationToken);

        var hashToVerify = user?.PasswordHash ?? _dummyPasswordHash;
        var isPasswordValid = authenticationSecurity.VerifyPassword(request.Password, hashToVerify);

        if (user is null || user.IsDisabled || !isPasswordValid)
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status401Unauthorized,
                "Email or password is incorrect.");
        }

        return await otpVerificationService.CreateChallengeAsync(
            user.Email,
            user.Id,
            ipAddress,
            cancellationToken);
    }

    public async Task<AuthOperation<AuthSession>> RefreshAsync(
        string refreshToken,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "Your session has expired. Sign in again.");
        }

        var refreshTokenHash = authenticationSecurity.HashToken(refreshToken);
        var existingSession = await dbContext.AuthSessions.SingleOrDefaultAsync(
            session => session.RefreshTokenHash == refreshTokenHash,
            cancellationToken);

        var currentTimeUtc = DateTime.UtcNow;

        if (existingSession is null)
        {
            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "Your session has expired. Sign in again.");
        }

        if (existingSession.RevokedAtUtc is not null)
        {
            var activeSessions = await dbContext.AuthSessions
                .Where(session => session.UserId == existingSession.UserId && session.RevokedAtUtc == null)
                .ToListAsync(cancellationToken);

            foreach (var activeSession in activeSessions)
            {
                activeSession.RevokedAtUtc = currentTimeUtc;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogWarning(
                "Detected reuse of a rotated refresh token for account {AccountId}",
                existingSession.UserId);

            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "This session is no longer valid. Sign in again.");
        }

        if (existingSession.RefreshExpiresAtUtc <= currentTimeUtc)
        {
            existingSession.RevokedAtUtc = currentTimeUtc;
            await dbContext.SaveChangesAsync(cancellationToken);

            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "Your session has expired. Sign in again.");
        }

        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == existingSession.UserId && !candidate.IsDisabled,
            cancellationToken);

        if (user is null)
        {
            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "Your session is no longer valid.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var rotatedSession = sessionFactory.Create(user, ipAddress, userAgent);
        existingSession.RevokedAtUtc = currentTimeUtc;
        existingSession.ReplacedBySessionId = rotatedSession.Record.Id;

        dbContext.AuthSessions.Add(rotatedSession.Record);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return AuthOperation<AuthSession>.Success(rotatedSession.Session);
    }

    public async Task LogoutAsync(
        string? refreshToken,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        var tokenHashes = new[] { refreshToken, accessToken }
            .Where(token => !string.IsNullOrWhiteSpace(token))
            .Select(token => authenticationSecurity.HashToken(token!))
            .Distinct()
            .ToArray();

        if (tokenHashes.Length == 0)
        {
            return;
        }

        var currentTimeUtc = DateTime.UtcNow;
        var matchingSessions = await dbContext.AuthSessions
            .Where(session => session.RevokedAtUtc == null &&
                (tokenHashes.Contains(session.RefreshTokenHash) || tokenHashes.Contains(session.AccessTokenHash)))
            .ToListAsync(cancellationToken);

        foreach (var session in matchingSessions)
        {
            session.RevokedAtUtc = currentTimeUtc;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AuthUserInfo?> ValidateAccessTokenAsync(
        string token,
        CancellationToken cancellationToken)
    {
        var accessTokenHash = authenticationSecurity.HashToken(token);
        var currentTimeUtc = DateTime.UtcNow;

        var session = await dbContext.AuthSessions
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.AccessTokenHash == accessTokenHash &&
                        item.RevokedAtUtc == null &&
                        item.AccessExpiresAtUtc > currentTimeUtc,
                cancellationToken);

        if (session is null)
        {
            return null;
        }

        var user = await dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                candidate => candidate.Id == session.UserId && !candidate.IsDisabled,
                cancellationToken);

        return user is null
            ? null
            : new AuthUserInfo(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName ?? string.Empty,
                string.IsNullOrWhiteSpace(user.Role) ? DefaultRoleName : user.Role);
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.GetBaseException() is SqlException sqlException &&
        sqlException.Number is UniqueConstraintViolationNumber or UniqueKeyViolationNumber;
}