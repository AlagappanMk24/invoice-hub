using InvoiceHub.Domain.Common;

namespace InvoiceHub.Domain.Entities.Settings
{
    public class EmailSettings : BaseEntity
    {
        public Guid CompanyId { get; set; }
        public string FromEmail { get; set; }
    }
}