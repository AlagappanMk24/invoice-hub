using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Entities.Companies;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceHub.Domain.Entities.Companies
{
    /// <summary>
    /// Represents bank account details for a company
    /// </summary>
    public class BankDetails : BaseEntity
    {
        //  References ──────────────────────────
        /// <summary>
        /// Foreign key to the company
        /// </summary>
        [Required]
        public Guid CompanyId { get; set; }

        /// <summary>
        /// Navigation property to the company
        /// </summary>
        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }

        /// <summary>
        /// Account name/alias (e.g., "Primary Account", "USD Account")
        /// </summary>
        [StringLength(100)]
        public string AccountAlias { get; set; }

        /// <summary>
        /// Account holder name (typically the company name)
        /// </summary>
        [Required]
        [StringLength(200)]
        public string AccountHolder { get; set; } = string.Empty;

        /// <summary>
        /// Bank name
        /// </summary>
        [Required]
        [StringLength(200)]
        public string BankName { get; set; } = string.Empty;

        /// <summary>
        /// Bank account number
        /// </summary>
        [Required]
        [StringLength(50)]
        public string AccountNumber { get; set; } = string.Empty;

        /// <summary>
        /// IFSC/SWIFT/BIC code
        /// </summary>
        [StringLength(50)]
        public string IfscCode { get; set; }

        /// <summary>
        /// Branch name
        /// </summary>
        [StringLength(200)]
        public string Branch { get; set; }

        /// <summary>
        /// Bank address
        /// </summary>
        [StringLength(500)]
        public string BankAddress { get; set; }

        /// <summary>
        /// Account type (e.g., Checking, Savings, Current, etc.)
        /// </summary>
        [StringLength(50)]
        public string AccountType { get; set; }

        /// <summary>
        /// Currency code for this bank account (ISO 4217)
        /// </summary>
        [StringLength(3)]
        public string Currency { get; set; } = "USD";

        /// <summary>
        /// Whether this is the default bank account for the company
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// Whether this bank account is active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// IBAN (International Bank Account Number)
        /// </summary>
        [StringLength(50)]
        public string Iban { get; set; }

        /// <summary>
        /// BIC (Business Identifier Code)
        /// </summary>
        [StringLength(50)]
        public string Bic { get; set; }

        /// <summary>
        /// Beneficiary name (if different from account holder)
        /// </summary>
        [StringLength(200)]
        public string BeneficiaryName { get; set; }

        /// <summary>
        /// Notes about this bank account
        /// </summary>
        [StringLength(500)]
        public string Notes { get; set; }
    }
}