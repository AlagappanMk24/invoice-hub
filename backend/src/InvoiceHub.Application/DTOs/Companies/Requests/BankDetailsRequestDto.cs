using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Companies.Requests
{
    /// <summary>
    /// Request DTO for creating/updating bank details
    /// </summary>
    public class BankDetailsRequestDto
    {
        [Required(ErrorMessage = "Account holder name is required")]
        [StringLength(200, ErrorMessage = "Account holder name cannot exceed 200 characters")]
        public string AccountHolder { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bank name is required")]
        [StringLength(200, ErrorMessage = "Bank name cannot exceed 200 characters")]
        public string BankName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Account number is required")]
        [StringLength(50, ErrorMessage = "Account number cannot exceed 50 characters")]
        public string AccountNumber { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "IFSC code cannot exceed 50 characters")]
        public string? IfscCode { get; set; }

        [StringLength(200, ErrorMessage = "Branch name cannot exceed 200 characters")]
        public string? Branch { get; set; }

        [StringLength(500, ErrorMessage = "Bank address cannot exceed 500 characters")]
        public string? BankAddress { get; set; }

        [StringLength(50)]
        public string? AccountType { get; set; }

        [StringLength(3)]
        public string? Currency { get; set; }

        public bool IsDefault { get; set; }

        [StringLength(100)]
        public string? AccountAlias { get; set; }
    }
}