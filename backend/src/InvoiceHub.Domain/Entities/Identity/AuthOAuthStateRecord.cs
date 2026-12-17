using InvoiceHub.Domain.Common;

namespace InvoiceHub.Domain.Entities.Identity;

public sealed class AuthOAuthStateRecord : BaseEntity
{
    public string StateHash { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string ProtectedCodeVerifier { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
}