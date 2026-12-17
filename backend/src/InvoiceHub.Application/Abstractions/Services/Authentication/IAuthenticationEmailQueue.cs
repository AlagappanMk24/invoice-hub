namespace InvoiceHub.Application.Abstractions.Services.Authentication
{
    public interface IAuthenticationEmailQueue
    {
        bool TryQueuePasswordReset(string email, string resetUrl);
    }
}