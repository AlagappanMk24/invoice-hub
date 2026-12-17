using InvoiceHub.Application.DTOs.Companies.Responses;

namespace InvoiceHub.Application.DTOs.Invoices.Responses
{
    /// <summary>
    /// Lightweight DTO for invoice display - only fields needed for viewing
    /// </summary>
    public class InvoiceDisplayDto
    {
        // ── Identity ──────────────────────────────
        public Guid Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string? PONumber { get; set; }

        // ── Dates ─────────────────────────────────
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? SentDate { get; set; }
        public DateTime? PaidDate { get; set; }

        // ── Status ────────────────────────────────
        public string InvoiceStatus { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        // ── Parties ───────────────────────────────
        public Guid CustomerId { get; set; }
        public CustomerDisplayDto Customer { get; set; } = new();
        public Guid CompanyId { get; set; }
        public string? CompanyName { get; set; }

        // ── Financial ─────────────────────────────
        public string Currency { get; set; } = "USD";
        public decimal Subtotal { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal ShippingAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public string? AdjustmentDescription { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal AmountDue { get; set; }
        public string AmountInWords { get; set; } = string.Empty;

        // ── Payment ───────────────────────────────
        public string? PaymentMethod { get; set; }
        public string? PaymentGateway { get; set; }
        public string? PaymentTerms { get; set; }

        // ── Notes ─────────────────────────────────
        public string? CustomerNotes { get; set; }
        public string? InternalNotes { get; set; }
        public string? TermsAndConditions { get; set; }
        public string? FooterNote { get; set; }
        public string? ProjectDetail { get; set; }

        // ── Collections (only needed fields) ──────
        public List<InvoiceItemDisplayDto> Items { get; set; } = [];
        public List<InvoiceTaxDetailDisplayDto> TaxDetails { get; set; } = [];
        public List<InvoiceDiscountDisplayDto> Discounts { get; set; } = [];

        // ── Bank Details ──────────────────────────
        public BankDetailsDto? BankDetails { get; set; }
    }

    /// <summary>
    /// Customer display DTO - only fields needed for invoice view
    /// </summary>
    public class CustomerDisplayDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? TaxId { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? CountryName { get; set; }
    }

    /// <summary>
    /// Invoice item display DTO
    /// </summary>
    public class InvoiceItemDisplayDto
    {
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
        public string? TaxType { get; set; }
        public decimal TaxAmount { get; set; }
    }

    /// <summary>
    /// Tax detail display DTO
    /// </summary>
    public class InvoiceTaxDetailDisplayDto
    {
        public string TaxName { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal TaxAmount { get; set; }
    }

    /// <summary>
    /// Discount display DTO
    /// </summary>
    public class InvoiceDiscountDisplayDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public bool IsPercentage { get; set; }
        public decimal? CalculatedAmount { get; set; }
    }
}
