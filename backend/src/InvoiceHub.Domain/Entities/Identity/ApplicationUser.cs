using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Entities.Companies;
using InvoiceHub.Domain.Entities.Customers;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceHub.Domain.Entities.Identity;

/// <summary>
/// Represents a user within the application, extending the base identity user
/// with profile, account status, and tenant/customer associations.
/// </summary>
public class ApplicationUser : AppIdentityUser
{
    #region Profile Information

    public string? FullName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? StreetAddress { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? CountryCode { get; set; }

    #endregion

    #region Application State & UI

    [NotMapped]
    public string Role { get; set; } = string.Empty;

    public bool IsFirstLogin { get; set; } = true;
    public DateTime? LastLogin { get; set; }
    public bool IsDisabled { get; set; }
    public DateTime? PasswordChangedAtUtc { get; set; }

    #endregion

    #region Foreign Keys

    public Guid? CompanyId { get; set; }
    public Guid? CustomerId { get; set; }

    #endregion

    #region Navigation Properties

    [ForeignKey(nameof(CompanyId))]
    public virtual Company? Company { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; }

    #endregion
}