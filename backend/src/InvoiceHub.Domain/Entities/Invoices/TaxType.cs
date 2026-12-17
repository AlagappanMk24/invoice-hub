using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Entities.Companies;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceHub.Domain.Entities.Invoices;

public class TaxType : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
    [Required]
    [Range(0, 100)]
    public decimal Rate { get; set; }
    public Guid CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    public Company Company { get; set; }
}