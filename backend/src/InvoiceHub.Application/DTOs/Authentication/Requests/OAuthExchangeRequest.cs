using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Authentication.Requests
{
    public sealed record OAuthExchangeRequest(
        [Required, StringLength(4096, MinimumLength = 8)] string Code,
        [Required, StringLength(512, MinimumLength = 32)] string State);
}