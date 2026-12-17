using System.ComponentModel.DataAnnotations.Schema;
using InvoiceHub.Domain.Common;

namespace InvoiceHub.Domain.Entities.Identity;

public sealed class AuthLoginChallengeRecord : BaseEntity
{
    public Guid UserId { get; set; }
    public string ChallengeTokenHash { get; set; } = string.Empty;
    public string OtpHash { get; set; } = string.Empty;
    public string? OtpIdentifier { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime ResendAvailableAtUtc { get; set; }
    public DateTime? OtpLastSentAtUtc { get; set; }
    public int FailedAttempts { get; set; }
    public int ConsecutiveFailedAttempts { get; set; }
    public int ResendCount { get; set; }
    public DateTime? LockoutEndUtc { get; set; }
    public DateTime? LastAttemptAtUtc { get; set; }
    public string? LastAttemptIpAddress { get; set; }
    public bool IsConsumed { get; set; }

    [NotMapped]
    public bool IsLocked => LockoutEndUtc.HasValue && LockoutEndUtc.Value > DateTime.UtcNow;
}