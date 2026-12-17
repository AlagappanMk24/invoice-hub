using InvoiceHub.Domain.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceHub.Domain.Entities.RecurringInvoices
{
    /// <summary>
    /// Immutable audit log entry for a recurring invoice template,
    /// recording every configuration change or lifecycle event
    /// for compliance and traceability.
    /// </summary>
    public class RecurringInvoiceAuditLog : AuditLogBase
    {
        /// <summary>
        /// Foreign key to the recurring invoice template this log entry belongs to.
        /// </summary>
        [Required]
        public Guid RecurringInvoiceId { get; set; }

        /// <summary>
        /// Navigation property to the parent <see cref="RecurringInvoice"/> template.
        /// </summary>
        [ForeignKey("RecurringInvoiceId")]
        public RecurringInvoice RecurringInvoice { get; set; }
    }
}
