using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using InvoiceHub.Infrastructure.Services.Authentication.Sessions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed class OtpVerificationService(
    InvoiceHubDbContext dbContext,
    IAuthenticationEmailSender emailSender,
    IDataProtectionProvider dataProtectionProvider,
    IAuthenticationSecurity authenticationSecurity,
    IAuthenticationSessionFactory sessionFactory,
    IConfiguration configuration,
    ILogger<OtpVerificationService> logger) : IOtpVerificationService
{
    private const string ProtectorPurpose = "InvoiceHub.Auth.Otp.v1";
    private const int OtpMinValue = 0;
    private const int OtpMaxExclusive = 1_000_000;

    private readonly IDataProtector _otpProtector =
        dataProtectionProvider.CreateProtector(ProtectorPurpose);

    public async Task<AuthOperation<LoginChallenge>> CreateChallengeAsync(
        string email,
        Guid userId,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == userId && !candidate.IsDisabled,
            cancellationToken);

        var recipientEmail = !string.IsNullOrWhiteSpace(user?.Email) ? user.Email : email;
        if (user is null || string.IsNullOrWhiteSpace(recipientEmail))
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status401Unauthorized,
                "Sign-in could not be completed.");
        }

        var currentTimeUtc = DateTime.UtcNow;
        var challengeToken = authenticationSecurity.CreateOpaqueToken();
        var otpCode = GenerateSixDigitCode();

        var lifetimeMinutes = GetClampedInt("Authentication:OtpLifetimeMinutes", fallback: 5, minimum: 1, maximum: 10);
        var resendCooldownSeconds = GetClampedInt("Authentication:OtpResendCooldownSeconds", fallback: 60, minimum: 30, maximum: 600);

        var challengeRecord = new AuthLoginChallengeRecord
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            ChallengeTokenHash = authenticationSecurity.HashToken(challengeToken),
            OtpHash = _otpProtector.Protect(otpCode),
            CreatedAtUtc = currentTimeUtc,
            ExpiresAtUtc = currentTimeUtc.AddMinutes(lifetimeMinutes),
            ResendAvailableAtUtc = currentTimeUtc.AddSeconds(resendCooldownSeconds)
        };

        dbContext.AuthLoginChallenges.Add(challengeRecord);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await emailSender.SendOtpAsync(recipientEmail, otpCode, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            challengeRecord.IsConsumed = true;
            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception cleanupException)
            {
                logger.LogWarning(
                    cleanupException,
                    "Failed to mark OTP challenge {ChallengeId} as consumed after send failure",
                    challengeRecord.Id);
            }

            logger.LogError(exception, "Could not send sign-in code for account {AccountId}", user.Id);
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status503ServiceUnavailable,
                "We could not send a verification code. Please try again shortly.");
        }

        logger.LogInformation(
            "Sign-in challenge created for account {AccountId} from {ClientIp}",
            user.Id,
            ipAddress);

        var loginChallenge = new LoginChallenge(
            challengeToken,
            challengeRecord.ExpiresAtUtc,
            challengeRecord.ResendAvailableAtUtc,
            authenticationSecurity.MaskEmail(recipientEmail));

        return AuthOperation<LoginChallenge>.Success(loginChallenge);
    }

    public async Task<AuthOperation<AuthSession>> VerifyAsync(
        VerifyOtpRequest request,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken)
    {
        var challengeTokenHash = authenticationSecurity.HashToken(request.ChallengeToken);
        var challengeRecord = await dbContext.AuthLoginChallenges.SingleOrDefaultAsync(
            item => item.ChallengeTokenHash == challengeTokenHash,
            cancellationToken);

        var currentTimeUtc = DateTime.UtcNow;

        if (challengeRecord is null || challengeRecord.IsConsumed || challengeRecord.ExpiresAtUtc <= currentTimeUtc)
        {
            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "This verification challenge has expired. Start sign-in again.");
        }

        var maxAttempts = GetClampedInt("Authentication:OtpMaxAttempts", fallback: 5, minimum: 3, maximum: 10);

        if (challengeRecord.FailedAttempts >= maxAttempts)
        {
            challengeRecord.IsConsumed = true;
            await dbContext.SaveChangesAsync(cancellationToken);
            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status429TooManyRequests,
                "Too many incorrect codes. Start sign-in again.");
        }

        var isCodeValid = false;
        try
        {
            var protectedCode = _otpProtector.Unprotect(challengeRecord.OtpHash);
            isCodeValid = authenticationSecurity.FixedTimeEquals(protectedCode, request.Code);
        }
        catch (CryptographicException)
        {
            isCodeValid = false;
        }

        if (!isCodeValid)
        {
            challengeRecord.FailedAttempts++;
            if (challengeRecord.FailedAttempts >= maxAttempts)
            {
                challengeRecord.IsConsumed = true;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            var remainingAttempts = Math.Max(0, maxAttempts - challengeRecord.FailedAttempts);
            var statusCode = challengeRecord.IsConsumed
                ? StatusCodes.Status429TooManyRequests
                : StatusCodes.Status400BadRequest;
            var message = challengeRecord.IsConsumed
                ? "Too many incorrect codes. Start sign-in again."
                : $"That code is incorrect. {remainingAttempts} attempt(s) remain.";

            return AuthOperation<AuthSession>.Failure(statusCode, message);
        }

        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == challengeRecord.UserId && !candidate.IsDisabled,
            cancellationToken);

        if (user is null)
        {
            challengeRecord.IsConsumed = true;
            await dbContext.SaveChangesAsync(cancellationToken);
            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "Sign-in could not be completed.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        challengeRecord.IsConsumed = true;
        var createdSession = sessionFactory.Create(user, ipAddress, userAgent);
        dbContext.AuthSessions.Add(createdSession.Record);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation("Account {AccountId} completed two-step sign-in", user.Id);
        return AuthOperation<AuthSession>.Success(createdSession.Session);
    }

    public async Task<AuthOperation<LoginChallenge>> ResendAsync(
        ResendOtpRequest request,
        CancellationToken cancellationToken)
    {
        var challengeTokenHash = authenticationSecurity.HashToken(request.ChallengeToken);
        var challengeRecord = await dbContext.AuthLoginChallenges.SingleOrDefaultAsync(
            item => item.ChallengeTokenHash == challengeTokenHash,
            cancellationToken);

        var currentTimeUtc = DateTime.UtcNow;

        if (challengeRecord is null || challengeRecord.IsConsumed || challengeRecord.ExpiresAtUtc <= currentTimeUtc)
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status401Unauthorized,
                "This verification challenge has expired. Start sign-in again.");
        }

        var maxResends = GetClampedInt("Authentication:OtpMaxResends", fallback: 3, minimum: 1, maximum: 5);
        if (challengeRecord.ResendCount >= maxResends)
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status429TooManyRequests,
                "The resend limit has been reached. Start sign-in again.");
        }

        if (challengeRecord.ResendAvailableAtUtc > currentTimeUtc)
        {
            var secondsRemaining = (int)Math.Ceiling((challengeRecord.ResendAvailableAtUtc - currentTimeUtc).TotalSeconds);
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status429TooManyRequests,
                $"Please wait {secondsRemaining} seconds before requesting another code.");
        }

        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == challengeRecord.UserId && !candidate.IsDisabled,
            cancellationToken);

        if (user is null || string.IsNullOrWhiteSpace(user.Email))
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status401Unauthorized,
                "Sign-in could not be completed.");
        }

        var otpCode = GenerateSixDigitCode();
        var lifetimeMinutes = GetClampedInt("Authentication:OtpLifetimeMinutes", fallback: 5, minimum: 1, maximum: 10);
        var resendCooldownSeconds = GetClampedInt("Authentication:OtpResendCooldownSeconds", fallback: 60, minimum: 30, maximum: 600);

        var previousOtpHash = challengeRecord.OtpHash;
        var previousExpiresAtUtc = challengeRecord.ExpiresAtUtc;
        var previousResendAvailableAtUtc = challengeRecord.ResendAvailableAtUtc;
        var previousFailedAttempts = challengeRecord.FailedAttempts;
        var previousResendCount = challengeRecord.ResendCount;

        challengeRecord.OtpHash = _otpProtector.Protect(otpCode);
        challengeRecord.ExpiresAtUtc = currentTimeUtc.AddMinutes(lifetimeMinutes);
        challengeRecord.ResendAvailableAtUtc = currentTimeUtc.AddSeconds(resendCooldownSeconds);
        challengeRecord.FailedAttempts = 0;
        challengeRecord.ResendCount++;

        await dbContext.SaveChangesAsync(cancellationToken);

        try
        {
            await emailSender.SendOtpAsync(user.Email, otpCode, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            challengeRecord.OtpHash = previousOtpHash;
            challengeRecord.ExpiresAtUtc = previousExpiresAtUtc;
            challengeRecord.ResendAvailableAtUtc = previousResendAvailableAtUtc;
            challengeRecord.FailedAttempts = previousFailedAttempts;
            challengeRecord.ResendCount = previousResendCount;
            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogError(exception, "Could not resend sign-in code for account {AccountId}", user.Id);
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status503ServiceUnavailable,
                "We could not send a verification code. Please try again shortly.");
        }

        var refreshedChallenge = new LoginChallenge(
            request.ChallengeToken,
            challengeRecord.ExpiresAtUtc,
            challengeRecord.ResendAvailableAtUtc,
            authenticationSecurity.MaskEmail(user.Email));

        return AuthOperation<LoginChallenge>.Success(refreshedChallenge);
    }

    private static string GenerateSixDigitCode() =>
        RandomNumberGenerator.GetInt32(OtpMinValue, OtpMaxExclusive).ToString("D6");

    private int GetClampedInt(string configKey, int fallback, int minimum, int maximum)
    {
        var rawValue = configuration[configKey];
        var parsedValue = int.TryParse(rawValue, out var configuredValue) ? configuredValue : fallback;
        return Math.Clamp(parsedValue, minimum, maximum);
    }
}