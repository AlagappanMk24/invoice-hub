using InvoiceHub.Domain.Entities.Companies;
using InvoiceHub.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    private static readonly ValueConverter<Email, string> EmailConverter =
        new(email => email.Value, value => new Email(value));

    private static readonly ValueConverter<PhoneNumber, string> PhoneNumberConverter =
        new(phone => phone.Value, value => new PhoneNumber(value));

    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.TaxId)
            .HasMaxLength(100);

        builder.Property(c => c.BaseCurrency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("USD");

        builder.Property(c => c.Email)
            .HasConversion(EmailConverter)
            .HasMaxLength(100);

        builder.Property(c => c.PhoneNumber)
            .HasConversion(PhoneNumberConverter)
            .HasMaxLength(20);

        builder.Property(c => c.CreatedByUserId)
            .HasMaxLength(450);

        builder.OwnsOne(c => c.Address, address =>
        {
            address.Property(a => a.AddressLine1)
                .IsRequired()
                .HasMaxLength(200);

            address.Property(a => a.AddressLine2)
                .HasMaxLength(200);

            address.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100);

            address.Property(a => a.State)
                .HasMaxLength(100);

            address.Property(a => a.ZipCode)
                .IsRequired()
                .HasMaxLength(20);

            address.Property(a => a.CountryCode)
                .IsRequired()
                .HasMaxLength(2);

            address.Property(a => a.CountryName)
                .IsRequired()
                .HasMaxLength(100);
        });

        builder.HasMany(c => c.BankDetails)
            .WithOne(b => b.Company)
            .HasForeignKey(b => b.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}