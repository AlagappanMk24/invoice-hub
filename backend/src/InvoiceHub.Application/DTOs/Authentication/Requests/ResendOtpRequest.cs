using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Authentication.Requests
{
    public sealed record ResendOtpRequest(
        [Required, StringLength(512, MinimumLength = 32)] string ChallengeToken);
}