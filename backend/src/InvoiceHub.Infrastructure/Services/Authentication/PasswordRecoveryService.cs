using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed class PasswordRecoveryService(
    InvoiceHubDbContext dbContext,
    IAuthenticationSecurity authenticationSecurity,
    IAuthenticationEmailQueue emailQueue,
    IConfiguration configuration,
    ILogger<PasswordRecoveryService> logger) : IPasswordRecoveryService
{
    private const string GenericRecoveryMessage =
        "If an account matches that email, password reset instructions will be sent.";

    private const string DefaultFrontendBaseUrl = "http://localhost:4200";
    private const int MinimumResponseDelayMilliseconds = 250;

    public async Task<AuthOperation<bool>> ForgotPasswordAsync(
        ForgotPasswordAuthRequest request,
        CancellationToken ct)
    {
        // Step 1: Record the start time (for anti-enumeration timing padding).
        var operationStartUtc = DateTime.UtcNow;

        // Step 2: Normalize the email.
        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);

        // Step 3: Look up the user by normalized email.
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.NormalizedEmail == normalizedEmail,
            ct);

        // Step 4: If user exists AND is active AND has an email → create a reset token.
        if (user is not null && !user.IsDisabled && !string.IsNullOrWhiteSpace(user.Email))
        {
            var currentTimeUtc = DateTime.UtcNow;

            // Step 4a: Read configured reset lifetime (clamped 5–120 minutes).
            var resetLifetimeMinutes = GetClampedInt(
                "Authentication:PasswordResetLifetimeMinutes",
                fallback: 30,
                minimum: 5,
                maximum: 120);

            // Step 4b: Generate an opaque reset token (only the hash is stored).
            var rawResetToken = authenticationSecurity.CreateOpaqueToken();

            // Step 4c: Build and add the reset record.
            var passwordResetRecord = new AuthPasswordResetRecord
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = authenticationSecurity.HashToken(rawResetToken),
                CreatedAtUtc = currentTimeUtc,
                ExpiresAtUtc = currentTimeUtc.AddMinutes(resetLifetimeMinutes)
            };
            dbContext.AuthPasswordResets.Add(passwordResetRecord);

            // Step 4d: Save the record.
            await dbContext.SaveChangesAsync(ct);

            // Step 4e: Read frontend URL (fallback: localhost:4200).
            var frontendBaseUrl = configuration["Authentication:FrontendBaseUrl"]?.TrimEnd('/')
                ?? DefaultFrontendBaseUrl;

            // Step 4f: Build the reset URL.
            //          Token goes in the FRAGMENT (#) so it's not logged by proxies/servers.
            var resetUrl =
                $"{frontendBaseUrl}/reset-password?email={Uri.EscapeDataString(user.Email)}#{Uri.EscapeDataString(rawResetToken)}";

            // Step 4g: Try to enqueue the email (non-blocking). If queue is full → log warning.
            var queued = emailQueue.TryQueuePasswordReset(user.Email, resetUrl);
            if (!queued)
            {
                logger.LogWarning("Password recovery email queue is full for account {AccountId}", user.Id);
            }
        }

        // Step 5: Pad response time to at least 250ms so "user exists" vs "doesn't" can't be timed.
        var elapsed = DateTime.UtcNow - operationStartUtc;
        var remainingDelay = TimeSpan.FromMilliseconds(MinimumResponseDelayMilliseconds) - elapsed;
        if (remainingDelay > TimeSpan.Zero)
            await Task.Delay(remainingDelay, ct);

        // Step 6: Always return the same generic success message.
        return AuthOperation<bool>.Success(true, StatusCodes.Status200OK, GenericRecoveryMessage);
    }

    public async Task<AuthOperation<bool>> ResetPasswordAsync(ResetPasswordAuthRequest request, CancellationToken ct)
    {
        // Step 1: Hash the incoming token and find the reset record.
        var resetTokenHash = authenticationSecurity.HashToken(request.Token);
        var passwordResetRecord = await dbContext.AuthPasswordResets.SingleOrDefaultAsync(
            record => record.TokenHash == resetTokenHash,
            ct);

        var currentTimeUtc = DateTime.UtcNow;

        // Step 2: Validate the record — must exist, not consumed, not expired.
        if (passwordResetRecord is null ||
            passwordResetRecord.ConsumedAtUtc is not null ||
            passwordResetRecord.ExpiresAtUtc <= currentTimeUtc)
        {
            return AuthOperation<bool>.Failure(400, "This password reset link is invalid or has expired.");
        }

        // Step 3: Load the user AND verify the email matches the record.
        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == passwordResetRecord.UserId && !candidate.IsDisabled,
            ct);

        if (user is null || !string.Equals(user.NormalizedEmail, normalizedEmail, StringComparison.Ordinal))
        {
            return AuthOperation<bool>.Failure(400, "This password reset link is invalid or has expired.");
        }

        // Step 4: Start a transaction.
        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

        // Step 5: Update the user's password hash + timestamp.
        user.PasswordHash = authenticationSecurity.HashPassword(request.NewPassword);
        user.PasswordChangedAtUtc = currentTimeUtc;

        // Step 6: Mark THIS reset token as consumed.
        passwordResetRecord.ConsumedAtUtc = currentTimeUtc;

        // Step 7: Consume ALL other pending reset tokens for this user.
        var otherPendingResets = await dbContext.AuthPasswordResets
            .Where(record => record.UserId == user.Id &&
                             record.Id != passwordResetRecord.Id &&
                             record.ConsumedAtUtc == null)
            .ToListAsync(ct);

        foreach (var pendingReset in otherPendingResets)
            pendingReset.ConsumedAtUtc = currentTimeUtc;

        // Step 8: Revoke ALL active sessions (forces re-login on all devices).
        var activeSessions = await dbContext.AuthSessions
            .Where(session => session.UserId == user.Id && session.RevokedAtUtc == null)
            .ToListAsync(ct);

        foreach (var activeSession in activeSessions)
            activeSession.RevokedAtUtc = currentTimeUtc;

        // Step 9: Save all changes and commit the transaction.
        await dbContext.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        // Step 10: Return success.
        return AuthOperation<bool>.Success(true, 200, "Your password has been reset. Please sign in again.");
    }
    private int GetClampedInt(string configKey, int fallback, int minimum, int maximum)
    {
        var rawValue = configuration[configKey];
        var parsedValue = int.TryParse(rawValue, out var configuredValue) ? configuredValue : fallback;
        return Math.Clamp(parsedValue, minimum, maximum);
    }
}