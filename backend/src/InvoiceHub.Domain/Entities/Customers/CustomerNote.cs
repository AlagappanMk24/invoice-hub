using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Enums;

namespace InvoiceHub.Domain.Entities.Customers
{
    /// <summary>
    /// Represents a note attached to a customer.
    /// </summary>
    public class CustomerNote : BaseEntity
    {
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }
        public string Note { get; set; }
        public NoteType Type { get; set; } = NoteType.Internal;
        public bool IsPinned { get; set; }
    }
}