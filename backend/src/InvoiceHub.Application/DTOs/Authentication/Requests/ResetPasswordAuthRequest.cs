using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Authentication.Requests
{
    public sealed record ResetPasswordAuthRequest(
        [Required, EmailAddress, StringLength(254)] string Email,
        [Required, StringLength(512, MinimumLength = 32)] string Token,
        [Required, StringLength(128, MinimumLength = 12)] string NewPassword);
}