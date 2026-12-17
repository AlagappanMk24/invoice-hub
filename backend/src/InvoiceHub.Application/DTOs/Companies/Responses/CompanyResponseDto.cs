using InvoiceHub.Domain.ValueObjects;

namespace InvoiceHub.Application.DTOs.Companies.Responses
{
    public class CompanyResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? TaxId { get; set; }
        public Address? Address { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsDeleted { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
