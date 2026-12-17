using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Entities.Companies;

namespace InvoiceHub.Domain.Entities.Customers
{
    /// <summary>
    /// Represents a customer group for segmentation.
    /// </summary>
    public class CustomerGroup : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        public List<Customer> Customers { get; set; } = new();
    }
}