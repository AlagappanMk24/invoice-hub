namespace InvoiceHub.Application.DTOs.Companies.Responses
{
    /// <summary>
    /// Bank details DTO
    /// </summary>
    public class BankDetailsDto
    {
        public string AccountHolder { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string IfscCode { get; set; } = string.Empty;
        public string? Branch { get; set; }
        public string? BankAddress { get; set; }
        public string? BeneficiaryName { get; set; }
    }
}
