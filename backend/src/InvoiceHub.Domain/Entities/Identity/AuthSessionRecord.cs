using InvoiceHub.Domain.Common;

namespace InvoiceHub.Domain.Entities.Identity;
public sealed class AuthSessionRecord : BaseEntity
{
    public Guid UserId { get; set; }
    public string AccessTokenHash { get; set; } = string.Empty;
    public string RefreshTokenHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime AccessExpiresAtUtc { get; set; }
    public DateTime RefreshExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Guid? ReplacedBySessionId { get; set; }
    public string? CreatedIpAddress { get; set; }
    public string? UserAgent { get; set; }
}