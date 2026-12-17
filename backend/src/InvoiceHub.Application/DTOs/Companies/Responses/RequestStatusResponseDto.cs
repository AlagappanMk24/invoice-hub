namespace InvoiceHub.Application.DTOs.Companies.Responses
{
    public class RequestStatusResponseDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public DateTime RequestedAt { get; set; }
        public string Status { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string RejectionReason { get; set; }
    }
}