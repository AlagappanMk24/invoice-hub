using InvoiceHub.Domain.Entities.RecurringInvoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class RecurringInvoiceConfiguration : IEntityTypeConfiguration<RecurringInvoice>
{
    public void Configure(EntityTypeBuilder<RecurringInvoice> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.Description)
            .HasMaxLength(1000);

        builder.Property(r => r.Frequency)
            .IsRequired();

        builder.Property(r => r.FrequencyInterval)
            .IsRequired();

        builder.Property(r => r.StartDate)
            .IsRequired();

        builder.Property(r => r.NextInvoiceDate)
            .IsRequired();

        builder.Property(r => r.Status)
            .IsRequired();

        builder.Property(r => r.OverridePONumber)
            .HasMaxLength(50);

        builder.Property(r => r.OverrideCustomerNotes)
            .HasMaxLength(1000);

        builder.Property(r => r.OverrideTermsAndConditions)
            .HasMaxLength(500);

        builder.Property(r => r.OverrideFooterNote)
            .HasMaxLength(500);

        builder.Property(r => r.OverrideProjectDetail)
            .HasMaxLength(200);

        builder.Property(r => r.OverridePaymentMethod)
            .HasMaxLength(100);

        builder.Property(r => r.OverrideShippingAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(r => r.OverrideAdjustmentAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(r => r.OverrideAdjustmentDescription)
            .HasMaxLength(200);

        builder.HasOne(r => r.SourceInvoice)
            .WithMany()
            .HasForeignKey(r => r.SourceInvoiceId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.GeneratedInvoices)
            .WithOne(inst => inst.RecurringInvoice)
            .HasForeignKey(inst => inst.RecurringInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.AuditLogs)
            .WithOne(log => log.RecurringInvoice)
            .HasForeignKey(log => log.RecurringInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Customer)
            .WithMany(c => c.RecurringInvoices)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Company)
            .WithMany(co => co.RecurringInvoices)
            .HasForeignKey(r => r.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class RecurringInvoiceAuditLogConfiguration : IEntityTypeConfiguration<RecurringInvoiceAuditLog>
{
    public void Configure(EntityTypeBuilder<RecurringInvoiceAuditLog> builder)
    {
        builder.HasKey(log => log.Id);
    }
}

public sealed class RecurringInvoiceInstanceConfiguration : IEntityTypeConfiguration<RecurringInvoiceInstance>
{
    public void Configure(EntityTypeBuilder<RecurringInvoiceInstance> builder)
    {
        builder.HasKey(inst => inst.Id);

        builder.Property(inst => inst.GeneratedDate)
            .IsRequired();

        builder.Property(inst => inst.GeneratedInvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(inst => inst.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Property(inst => inst.Notes)
            .HasMaxLength(500);

        builder.Property(inst => inst.GenerationStatus)
            .IsRequired();

        builder.Property(inst => inst.ErrorMessage)
            .HasMaxLength(2000);

        builder.HasOne(inst => inst.Invoice)
            .WithMany()
            .HasForeignKey(inst => inst.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}