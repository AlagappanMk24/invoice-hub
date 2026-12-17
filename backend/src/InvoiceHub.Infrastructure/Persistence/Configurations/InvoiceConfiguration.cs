using InvoiceHub.Domain.Entities.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Ignore(i => i.IsRecurring);

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.AdjustmentAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.AdjustmentDescription)
            .HasMaxLength(200);

        builder.Property(i => i.AmountPaid)
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.AmountDue)
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.AmountRefunded)
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.BaseCurrencySubtotal)
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.BaseCurrencyTotalAmount)
          .HasColumnType("decimal(18,2)");

        builder.Property(i => i.BaseCurrencyAmountPaid)
                  .HasColumnType("decimal(18,2)");

        builder.Property(i => i.BaseCurrencyAmountDue)
                  .HasColumnType("decimal(18,2)");

        builder.Property(i => i.PaymentGateway)
            .HasMaxLength(50);

        builder.Property(i => i.PaymentTransactionId)
            .HasMaxLength(500);

        builder.Property(i => i.SourceSystem)
            .HasMaxLength(200);

        builder.HasOne(i => i.RecurringInvoice)
            .WithMany()
            .HasForeignKey(i => i.RecurringInvoiceId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.InvoiceItems)
            .WithOne(item => item.Invoice)
            .HasForeignKey(item => item.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.TaxDetails)
            .WithOne(tax => tax.Invoice)
            .HasForeignKey(tax => tax.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.Discounts)
            .WithOne(discount => discount.Invoice)
            .HasForeignKey(discount => discount.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.InvoiceAttachments)
            .WithOne(att => att.Invoice)
            .HasForeignKey(att => att.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.Payments)
            .WithOne(p => p.Invoice)
            .HasForeignKey(p => p.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.AuditLogs)
            .WithOne(log => log.Invoice)
            .HasForeignKey(log => log.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Customer)
            .WithMany(c => c.Invoices)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Company)
            .WithMany(co => co.Invoices)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
    public void Configure(EntityTypeBuilder<InvoiceItem> builder)
    {
        builder.HasKey(item => item.Id);

        builder.Property(item => item.TaxAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(item => item.TotalAmount)
            .HasColumnType("decimal(18,2)");
    }
}

public sealed class InvoiceTaxDetailConfiguration : IEntityTypeConfiguration<InvoiceTaxDetail>
{
    public void Configure(EntityTypeBuilder<InvoiceTaxDetail> builder)
    {
        builder.HasKey(tax => tax.Id);
    }
}

public sealed class InvoiceDiscountConfiguration : IEntityTypeConfiguration<InvoiceDiscount>
{
    public void Configure(EntityTypeBuilder<InvoiceDiscount> builder)
    {
        builder.HasKey(discount => discount.Id);
    }
}

public sealed class InvoiceAttachmentConfiguration : IEntityTypeConfiguration<InvoiceAttachment>
{
    public void Configure(EntityTypeBuilder<InvoiceAttachment> builder)
    {
        builder.HasKey(att => att.Id);

        builder.Property(att => att.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(att => att.FilePath)
            .HasMaxLength(1000);

        builder.Property(att => att.FileUrl)
            .HasMaxLength(500);

        builder.Property(att => att.ContentType)
            .HasMaxLength(100);

        builder.Property(att => att.Description)
            .HasMaxLength(500);
    }
}

public sealed class InvoiceAuditLogConfiguration : IEntityTypeConfiguration<InvoiceAuditLog>
{
    public void Configure(EntityTypeBuilder<InvoiceAuditLog> builder)
    {
        builder.HasKey(log => log.Id);

        builder.Property(log => log.Action)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(log => log.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(log => log.Changes)
            .HasMaxLength(2000);

        builder.Property(log => log.IpAddress)
            .HasMaxLength(45);

        builder.Property(log => log.UserAgent)
            .HasMaxLength(500);
    }
}

public sealed class InvoicePaymentConfiguration : IEntityTypeConfiguration<InvoicePayment>
{
    public void Configure(EntityTypeBuilder<InvoicePayment> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.PaymentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.InvoiceNumber)
            .HasMaxLength(50);

        builder.Property(p => p.PaymentMethod)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.TransactionId)
            .HasMaxLength(200);

        builder.Property(p => p.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(p => p.CheckNumber)
            .HasMaxLength(50);

        builder.Property(p => p.BankName)
            .HasMaxLength(100);

        builder.Property(p => p.CardLast4)
            .HasMaxLength(4);

        builder.Property(p => p.CardBrand)
            .HasMaxLength(20);

        builder.Property(p => p.CustomerNotes)
            .HasMaxLength(500);

        builder.Property(p => p.InternalNotes)
            .HasMaxLength(500);

        builder.Property(p => p.ProcessedBy)
            .HasMaxLength(100);

        builder.Property(p => p.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.AppliedAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.UnappliedAmount)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(p => p.Customer)
            .WithMany()
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Company)
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class InvoiceSequenceConfiguration : IEntityTypeConfiguration<InvoiceSequence>
{
    public void Configure(EntityTypeBuilder<InvoiceSequence> builder)
    {
        builder.HasKey(seq => seq.CompanyId);

        builder.Property(seq => seq.CompanyId)
            .ValueGeneratedNever();

        builder.Property(seq => seq.Version)
            .IsConcurrencyToken();
    }
}

public sealed class InvoiceSettingsConfiguration : IEntityTypeConfiguration<InvoiceSettings>
{
    public void Configure(EntityTypeBuilder<InvoiceSettings> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.InvoicePrefix)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(s => s.InvoiceNumberFormat)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Separator)
            .HasMaxLength(10);

        builder.Property(s => s.DefaultDiscountType)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(s => s.MaxDiscountAmount)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(s => s.Company)
            .WithMany()
            .HasForeignKey(s => s.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TaxTypeConfiguration : IEntityTypeConfiguration<TaxType>
{
    public void Configure(EntityTypeBuilder<TaxType> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.Rate)
            .HasColumnType("decimal(18,4)");

        builder.HasOne(t => t.Company)
            .WithMany()
            .HasForeignKey(t => t.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}