using InvoiceHub.Application.DTOs.Authentication.Requests;

namespace InvoiceHub.Application.Abstractions.Services.Authentication;

public interface IPasswordRecoveryService
{
    Task<AuthOperation<bool>> ForgotPasswordAsync(
        ForgotPasswordAuthRequest request,
        CancellationToken cancellationToken);

    Task<AuthOperation<bool>> ResetPasswordAsync(
        ResetPasswordAuthRequest request,
        CancellationToken cancellationToken);
}