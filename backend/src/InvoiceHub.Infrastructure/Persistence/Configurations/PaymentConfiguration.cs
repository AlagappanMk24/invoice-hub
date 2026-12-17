using InvoiceHub.Domain.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.PaymentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => new { p.CompanyId, p.PaymentNumber })
            .IsUnique();

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.AppliedAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.UnappliedAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.PaymentMethod)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.PaymentStatus)
            .IsRequired();

        builder.Property(p => p.PaymentType)
            .IsRequired();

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

        builder.HasOne(p => p.Invoice)
            .WithMany()
            .HasForeignKey(p => p.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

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