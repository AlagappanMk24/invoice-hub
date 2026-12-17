namespace InvoiceHub.Application.Abstractions.Services.Authentication
{
    public interface IAuthenticationEmailSender
    {
        Task SendOtpAsync(string email, string code, CancellationToken cancellationToken);
        Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken);
    }
}