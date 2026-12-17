namespace InvoiceHub.Infrastructure.Services.Authentication;
public sealed record PasswordResetEmailMessage(string Email, string ResetUrl);