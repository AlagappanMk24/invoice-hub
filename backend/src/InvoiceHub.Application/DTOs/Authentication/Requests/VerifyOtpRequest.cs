using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Authentication.Requests
{
    public sealed record VerifyOtpRequest(
        [Required, StringLength(512, MinimumLength = 32)] string ChallengeToken,
        [Required, RegularExpression("^[0-9]{6}$")] string Code);
}