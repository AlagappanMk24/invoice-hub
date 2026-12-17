using InvoiceHub.Domain.Common;

namespace InvoiceHub.Domain.Entities.Identity;
public sealed class AuthPasswordResetRecord : BaseEntity
{
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
}