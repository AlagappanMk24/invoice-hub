using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Authentication.Requests
{
    public sealed record LoginAuthRequest(
        [Required, EmailAddress, StringLength(254)] string Email,
        [Required, StringLength(128, MinimumLength = 1)] string Password);
}