namespace InvoiceHub.Application.Common.Models;

/// <summary>
/// Represents the result of an OTP validation attempt.
/// </summary>

public class OtpAttemptResult
{
    public bool IsSuccessful { get; set; }
    public bool IsLocked { get; set; }
    public int RemainingAttempts { get; set; }
    public int LockoutSecondsRemaining { get; set; } 
    public DateTime LockoutEnd { get; set; } // Added for precise lockout time
    public string ErrorMessage { get; set; }
    public int ProgressiveDelaySeconds { get; set; }
    public string ErrorType { get; set; } = string.Empty; // "InvalidOtp", "Expired", "Locked", "MaxAttempts"
}

/// <summary>
/// Represents the current OTP status for a user.
/// </summary>
