namespace InvoiceHub.Application.DTOs.Invoices.Responses
{
    /// <summary>
    /// Lightweight DTO for invoice list - only fields needed for display
    /// </summary>
    public class InvoiceListDto
    {
        public Guid Id { get; set; }
        public string InvoiceNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int CustomerId { get; set; }
        public string InvoiceStatus { get; set; }
        public string PaymentStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsOverdue { get; set; }
    }
}
