using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceHub.Domain.Abstractions
{
    public abstract class DiscountBase : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Description { get; set; }

        [Required]
        public DiscountType DiscountType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
    }
}