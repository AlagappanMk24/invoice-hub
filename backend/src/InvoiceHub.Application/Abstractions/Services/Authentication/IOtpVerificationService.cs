using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Application.Models.Authentication;

namespace InvoiceHub.Application.Abstractions.Services.Authentication;

public interface IOtpVerificationService
{
    Task<AuthOperation<LoginChallenge>> CreateChallengeAsync(string email, Guid userId, string? ipAddress, CancellationToken cancellationToken);
    Task<AuthOperation<AuthSession>> VerifyAsync(VerifyOtpRequest request, string? ipAddress, string? userAgent, CancellationToken cancellationToken);
    Task<AuthOperation<LoginChallenge>> ResendAsync(ResendOtpRequest request, CancellationToken cancellationToken);
}