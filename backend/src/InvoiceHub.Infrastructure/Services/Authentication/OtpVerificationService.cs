using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Application.Models.Authentication;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using InvoiceHub.Infrastructure.Services.Authentication.Sessions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Cmp;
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
        // Step 1. Re-load the user from DB (defense in depth — user may have been disabled since login).
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == userId && !candidate.IsDisabled,
            cancellationToken);

        // Step 2: Determine the recipient email (prefer the DB value).
        var recipientEmail = !string.IsNullOrWhiteSpace(user?.Email) ? user.Email : email;

        // Step 3: If user is gone or email is empty → fail.
        if (user is null || string.IsNullOrWhiteSpace(recipientEmail))
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status401Unauthorized,
                "We couldn't complete sign-in. Please sign in again.");
        }

        // Step 4: Generate the two secrets:
        //         - challengeToken: opaque, returned to client (proves this challenge belongs to them)
        //         - otpCode: 6 digits, emailed to user
        var currentTimeUtc = DateTime.UtcNow;
        var challengeToken = authenticationSecurity.CreateOpaqueToken();
        var otpCode = GenerateSixDigitCode();

        // Step 5: Read configured lifetimes (clamped to safe ranges).
        var lifetimeMinutes = GetClampedInt("Authentication:OtpLifetimeMinutes", fallback: 5, minimum: 1, maximum: 10);
        var resendCooldownSeconds = GetClampedInt("Authentication:OtpResendCooldownSeconds", fallback: 60, minimum: 30, maximum: 600);

        // Step 6: Build the DB record.
        //         - challenge token is HASHED (never stored raw)
        //         - OTP is ENCRYPTED with DataProtection (never stored raw)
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

        // Step 7: Add the record to EF Core.
        dbContext.AuthLoginChallenges.Add(challengeRecord);

        // Step 8: Save the record, then send the email.
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await emailSender.SendOtpAsync(recipientEmail, otpCode, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Step 8a: Email failed. Mark the challenge as consumed so it can't be used.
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

            // Step 8b: Log and return 503.
            logger.LogError(exception, "Could not send sign-in code for account {AccountId}", user.Id);
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status503ServiceUnavailable,
                "We couldn't send your code. Please try again in a moment.");
        }

        // Step 9: Log the challenge creation (audit trail).
        logger.LogInformation(
            "Sign-in challenge created for account {AccountId} from {ClientIp}",
            user.Id,
            ipAddress);

        // Step 10: Return the challenge token + masked email + expiry info to the client.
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
        CancellationToken ct)
    {
        // Step 1: Hash the incoming challenge token and find the matching challenge record.
        var challengeTokenHash = authenticationSecurity.HashToken(request.ChallengeToken);
        var challengeRecord = await dbContext.AuthLoginChallenges.SingleOrDefaultAsync(
            item => item.ChallengeTokenHash == challengeTokenHash,
            ct);

        var currentTimeUtc = DateTime.UtcNow;

        // Step 2: Reject if challenge is missing, already used, or expired.
        if (challengeRecord is null || challengeRecord.IsConsumed || challengeRecord.ExpiresAtUtc <= currentTimeUtc)
        {
            return AuthOperation<AuthSession>.Failure(
                StatusCodes.Status401Unauthorized,
                "That code has expired. Please sign in again to get a new one.");
        }

        // Step 3: Check the max-attempts limit (configurable, 3–10).
        var maxAttempts = GetClampedInt("Authentication:OtpMaxAttempts", fallback: 5, minimum: 3, maximum: 10);

        if (challengeRecord.FailedAttempts >= maxAttempts)
        {
            // Step 3a: Already at limit → consume the challenge and return 429.
            challengeRecord.IsConsumed = true;
            await dbContext.SaveChangesAsync(ct);
            return AuthOperation<AuthSession>.Failure(
                 StatusCodes.Status429TooManyRequests,
                 "Too many incorrect codes. Please sign in again to get a new one.");
        }

        // Step 4: Decrypt the stored OTP and compare in constant time.
        var isCodeValid = false;
        try
        {
            var protectedCode = _otpProtector.Unprotect(challengeRecord.OtpHash);
            isCodeValid = authenticationSecurity.FixedTimeEquals(protectedCode, request.Code);
        }
        catch (CryptographicException)
        {
            // Step 4a: Decryption failed (tampered/rotated key) → treat as invalid.
            isCodeValid = false;
        }

        // Step 5: If code is wrong:
        if (!isCodeValid)
        {
            // Step 5a: Increment the failed-attempt counter.
            challengeRecord.FailedAttempts++;

            // Step 5b: If we hit the limit, consume the challenge.
            if (challengeRecord.FailedAttempts >= maxAttempts)
                challengeRecord.IsConsumed = true;

            // Step 5c: Persist the counter change.
            await dbContext.SaveChangesAsync(ct);

            // Step 5d: Build a helpful message showing remaining attempts.
            var remainingAttempts = Math.Max(0, maxAttempts - challengeRecord.FailedAttempts);
            var statusCode = challengeRecord.IsConsumed ? 429 : 400;
            var message = challengeRecord.IsConsumed
                ? "Too many incorrect codes. Please sign in again to get a new one."
                : $"That code isn't right. You have {remainingAttempts} {(remainingAttempts == 1 ? "try" : "tries")} left.";

            return AuthOperation<AuthSession>.Failure(statusCode, message);
        }

        // Step 6: Code is correct → load the user; reject if missing or disabled.
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == challengeRecord.UserId && !candidate.IsDisabled,
            ct);

        // Step 7: Start a transaction to atomically consume challenge + create session.
        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

        // Step 7a: Mark challenge consumed (prevents replay).
        challengeRecord.IsConsumed = true;

        // Step 7b: Create the session (access token + refresh token + DB record).
        var createdSession = await sessionFactory.CreateAsync(user, ipAddress, userAgent, ct);
        dbContext.AuthSessions.Add(createdSession.Record);

        // Step 7c: Save and commit.
        await dbContext.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        // Step 8: Log the successful 2FA completion.
        logger.LogInformation("Account {AccountId} completed two-step sign-in", user.Id);

        // Step 9: Return the session to the controller.
        return AuthOperation<AuthSession>.Success(createdSession.Session);
    }
    public async Task<AuthOperation<LoginChallenge>> ResendAsync(
        ResendOtpRequest request,
        CancellationToken ct)
    {
        // Step 1: Hash the challenge token and find the challenge record.
        var challengeTokenHash = authenticationSecurity.HashToken(request.ChallengeToken);
        var challengeRecord = await dbContext.AuthLoginChallenges.SingleOrDefaultAsync(
            item => item.ChallengeTokenHash == challengeTokenHash,
            ct);

        var currentTimeUtc = DateTime.UtcNow;

        // Step 2: Validate challenge — must exist, not consumed, not expired.
        if (challengeRecord is null || challengeRecord.IsConsumed || challengeRecord.ExpiresAtUtc <= currentTimeUtc)
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status401Unauthorized,
                "That code has expired. Please sign in again to get a new one.");
        }

        // Step 3: Enforce the max resend count.
        var maxResends = GetClampedInt("Authentication:OtpMaxResends", fallback: 3, minimum: 1, maximum: 5);
        if (challengeRecord.ResendCount >= maxResends)
        {
            return AuthOperation<LoginChallenge>.Failure(
                StatusCodes.Status429TooManyRequests,
                "You've requested too many codes. Please sign in again.");
        }

        // Step 4: Enforce the cooldown between resends.
        if (challengeRecord.ResendAvailableAtUtc > currentTimeUtc)
        {
            var secondsRemaining = (int)Math.Ceiling((challengeRecord.ResendAvailableAtUtc - currentTimeUtc).TotalSeconds);
            return AuthOperation<LoginChallenge>.Failure(
              StatusCodes.Status429TooManyRequests,
              $"You can request a new code in {secondsRemaining} {(secondsRemaining == 1 ? "second" : "seconds")}.");
        }

        // Step 5: Load the user; ensure email exists.
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == challengeRecord.UserId && !candidate.IsDisabled,
            ct);

        if (user is null || string.IsNullOrWhiteSpace(user.Email))
            return AuthOperation<LoginChallenge>.Failure(401, "We couldn't complete sign-in. Please sign in again.");

        // Step 6: Generate a NEW 6-digit code and read lifetimes.
        var otpCode = GenerateSixDigitCode();
        var lifetimeMinutes = GetClampedInt("Authentication:OtpLifetimeMinutes", 5, 1, 10);
        var resendCooldownSeconds = GetClampedInt("Authentication:OtpResendCooldownSeconds", 60, 30, 600);

        // Step 7: SNAPSHOT the current values so we can rollback if email fails.
        var previousOtpHash = challengeRecord.OtpHash;
        var previousExpiresAtUtc = challengeRecord.ExpiresAtUtc;
        var previousResendAvailableAtUtc = challengeRecord.ResendAvailableAtUtc;
        var previousFailedAttempts = challengeRecord.FailedAttempts;
        var previousResendCount = challengeRecord.ResendCount;

        // Step 8: Update the record with the new OTP + reset counters.
        challengeRecord.OtpHash = _otpProtector.Protect(otpCode);
        challengeRecord.ExpiresAtUtc = currentTimeUtc.AddMinutes(lifetimeMinutes);
        challengeRecord.ResendAvailableAtUtc = currentTimeUtc.AddSeconds(resendCooldownSeconds);
        challengeRecord.FailedAttempts = 0;
        challengeRecord.ResendCount++;

        // Step 9: Persist the updated record.
        await dbContext.SaveChangesAsync(ct);

        // Step 10: Send the email. On failure → ROLLBACK the snapshot.
        try
        {
            await emailSender.SendOtpAsync(user.Email, otpCode, ct);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Step 10a: Restore all fields to their previous values.
            challengeRecord.OtpHash = previousOtpHash;
            challengeRecord.ExpiresAtUtc = previousExpiresAtUtc;
            challengeRecord.ResendAvailableAtUtc = previousResendAvailableAtUtc;
            challengeRecord.FailedAttempts = previousFailedAttempts;
            challengeRecord.ResendCount = previousResendCount;
            await dbContext.SaveChangesAsync(ct);

            logger.LogError(exception, "Could not resend sign-in code for account {AccountId}", user.Id);
            return AuthOperation<LoginChallenge>.Failure(
                503,
                "We couldn't send your code. Please try again in a moment.");
        }

        // Step 11: Return the refreshed challenge (same token, new expiry/cooldown).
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