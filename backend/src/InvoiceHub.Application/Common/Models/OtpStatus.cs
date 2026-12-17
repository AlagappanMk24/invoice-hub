namespace InvoiceHub.Application.Common.Models;

/// <summary>
/// Represents the result of an OTP validation attempt.
/// </summary>

public class OtpStatus
{
    public bool IsLocked { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public int FailedAttempts { get; set; }
    public int RemainingAttempts { get; set; }
    public int ConsecutiveFailures { get; set; }
    public DateTime OtpExpiry { get; set; }
    public bool CanResend { get; set; }
    public int? LockoutSecondsRemaining => IsLocked && LockoutEnd.HasValue
         ? (int)Math.Max(0, (LockoutEnd.Value - DateTime.UtcNow).TotalSeconds)
         : null;
}
