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
        CancellationToken cancellationToken)
    {
        var operationStartUtc = DateTime.UtcNow;
        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);

        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.NormalizedEmail == normalizedEmail,
            cancellationToken);

        if (user is not null && !user.IsDisabled && !string.IsNullOrWhiteSpace(user.Email))
        {
            var currentTimeUtc = DateTime.UtcNow;
            var resetLifetimeMinutes = GetClampedInt(
                "Authentication:PasswordResetLifetimeMinutes",
                fallback: 30,
                minimum: 5,
                maximum: 120);

            var rawResetToken = authenticationSecurity.CreateOpaqueToken();
            var passwordResetRecord = new AuthPasswordResetRecord
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = authenticationSecurity.HashToken(rawResetToken),
                CreatedAtUtc = currentTimeUtc,
                ExpiresAtUtc = currentTimeUtc.AddMinutes(resetLifetimeMinutes)
            };

            dbContext.AuthPasswordResets.Add(passwordResetRecord);
            await dbContext.SaveChangesAsync(cancellationToken);

            var frontendBaseUrl = configuration["Authentication:FrontendBaseUrl"]?.TrimEnd('/')
                ?? DefaultFrontendBaseUrl;

            var resetUrl =
                $"{frontendBaseUrl}/reset-password?email={Uri.EscapeDataString(user.Email)}#{Uri.EscapeDataString(rawResetToken)}";

            var queued = emailQueue.TryQueuePasswordReset(user.Email, resetUrl);
            if (!queued)
            {
                logger.LogWarning(
                    "Password recovery email queue is full for account {AccountId}",
                    user.Id);
            }
        }

        var elapsed = DateTime.UtcNow - operationStartUtc;
        var remainingDelay = TimeSpan.FromMilliseconds(MinimumResponseDelayMilliseconds) - elapsed;
        if (remainingDelay > TimeSpan.Zero)
        {
            await Task.Delay(remainingDelay, cancellationToken);
        }

        return AuthOperation<bool>.Success(true, StatusCodes.Status200OK, GenericRecoveryMessage);
    }

    public async Task<AuthOperation<bool>> ResetPasswordAsync(
        ResetPasswordAuthRequest request,
        CancellationToken cancellationToken)
    {
        var resetTokenHash = authenticationSecurity.HashToken(request.Token);
        var passwordResetRecord = await dbContext.AuthPasswordResets.SingleOrDefaultAsync(
            record => record.TokenHash == resetTokenHash,
            cancellationToken);

        var currentTimeUtc = DateTime.UtcNow;

        if (passwordResetRecord is null ||
            passwordResetRecord.ConsumedAtUtc is not null ||
            passwordResetRecord.ExpiresAtUtc <= currentTimeUtc)
        {
            return AuthOperation<bool>.Failure(
                StatusCodes.Status400BadRequest,
                "This password reset link is invalid or has expired.");
        }

        var normalizedEmail = authenticationSecurity.NormalizeEmail(request.Email);
        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == passwordResetRecord.UserId && !candidate.IsDisabled,
            cancellationToken);

        if (user is null || !string.Equals(user.NormalizedEmail, normalizedEmail, StringComparison.Ordinal))
        {
            return AuthOperation<bool>.Failure(
                StatusCodes.Status400BadRequest,
                "This password reset link is invalid or has expired.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        user.PasswordHash = authenticationSecurity.HashPassword(request.NewPassword);
        user.PasswordChangedAtUtc = currentTimeUtc;
        passwordResetRecord.ConsumedAtUtc = currentTimeUtc;

        var otherPendingResets = await dbContext.AuthPasswordResets
            .Where(record => record.UserId == user.Id &&
                             record.Id != passwordResetRecord.Id &&
                             record.ConsumedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var pendingReset in otherPendingResets)
        {
            pendingReset.ConsumedAtUtc = currentTimeUtc;
        }

        var activeSessions = await dbContext.AuthSessions
            .Where(session => session.UserId == user.Id && session.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var activeSession in activeSessions)
        {
            activeSession.RevokedAtUtc = currentTimeUtc;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return AuthOperation<bool>.Success(
            true,
            StatusCodes.Status200OK,
            "Your password has been reset. Please sign in again.");
    }
    private int GetClampedInt(string configKey, int fallback, int minimum, int maximum)
    {
        var rawValue = configuration[configKey];
        var parsedValue = int.TryParse(rawValue, out var configuredValue) ? configuredValue : fallback;
        return Math.Clamp(parsedValue, minimum, maximum);
    }
}