using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Entities.Customers;
using InvoiceHub.Domain.Entities.Invoices;
using InvoiceHub.Domain.Entities.RecurringInvoices;
using InvoiceHub.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace InvoiceHub.Domain.Entities.Companies
{
    public class Company : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public Guid TaxId { get; set; }
        public Address Address { get; set; }

        [StringLength(100)]
        public Email Email { get; set; }

        [StringLength(20)]
        public PhoneNumber PhoneNumber { get; set; }

        // Add base currency for the company
        [StringLength(3)]
        public string BaseCurrency { get; set; } = "USD"; // Default to USD

        [JsonIgnore]
        public List<Customer> Customers { get; set; } = [];

        /// <summary>
        /// Gets or sets the customer groups for this company.
        /// </summary>
        [JsonIgnore]
        public List<CustomerGroup> CustomerGroups { get; set; } = new();

        [JsonIgnore]
        public List<Invoice> Invoices { get; set; } = [];

        [JsonIgnore]
        public List<RecurringInvoice> RecurringInvoices { get; set; } = [];

        /// <summary>
        /// Gets or sets the bank details for this company.
        /// </summary>
        [JsonIgnore]
        public List<BankDetails> BankDetails { get; set; } = [];
        public Guid CreatedByUserId { get; set; }
    }
}