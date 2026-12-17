using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Authentication.Requests
{
    public sealed record RegisterAuthRequest(
        [Required, StringLength(120, MinimumLength = 2)] string FullName,
        [Required, EmailAddress, StringLength(254)] string Email,
        [Phone, StringLength(32)] string? PhoneNumber,
        [Required, StringLength(128, MinimumLength = 12)] string Password);
}