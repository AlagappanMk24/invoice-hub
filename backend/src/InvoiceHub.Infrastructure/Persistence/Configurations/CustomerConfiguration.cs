using InvoiceHub.Domain.Entities.Customers;
using InvoiceHub.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    private static readonly ValueConverter<Email, string> EmailConverter =
        new(email => email.Value, value => new Email(value));

    private static readonly ValueConverter<PhoneNumber, string> PhoneNumberConverter =
        new(phone => phone.Value, value => new PhoneNumber(value));

    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Email)
            .HasConversion(EmailConverter)
            .HasMaxLength(150);

        builder.Property(c => c.PhoneNumber)
            .HasConversion(PhoneNumberConverter)
            .HasMaxLength(20);

        builder.Property(c => c.TaxId)
            .HasMaxLength(100);

        builder.Property(c => c.Website)
            .HasMaxLength(250);

        builder.Property(c => c.CreditLimit)
            .HasColumnType("decimal(18,2)");

        builder.Property(c => c.TotalPurchases)
            .HasColumnType("decimal(18,2)");

        builder.Property(c => c.DefaultPaymentTerms)
            .HasMaxLength(50);

        builder.Property(c => c.DefaultCurrency)
            .HasMaxLength(3);

        builder.Property(c => c.Status)
            .IsRequired();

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

        builder.HasOne(c => c.Company)
            .WithMany(co => co.Customers)
            .HasForeignKey(c => c.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.CustomerGroup)
            .WithMany(g => g.Customers)
            .HasForeignKey(c => c.CustomerGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Contacts)
            .WithOne(co => co.Customer)
            .HasForeignKey(co => co.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Notes)
            .WithOne(n => n.Customer)
            .HasForeignKey(n => n.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Documents)
            .WithOne(d => d.Customer)
            .HasForeignKey(d => d.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class CustomerGroupConfiguration : IEntityTypeConfiguration<CustomerGroup>
{
    public void Configure(EntityTypeBuilder<CustomerGroup> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(g => g.Description)
            .HasMaxLength(500);

        builder.HasOne(g => g.Company)
            .WithMany(c => c.CustomerGroups)
            .HasForeignKey(g => g.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContact>
{
    public void Configure(EntityTypeBuilder<CustomerContact> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Email)
            .HasMaxLength(150);

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(c => c.Designation)
            .HasMaxLength(100);
    }
}

public sealed class CustomerCommunicationConfiguration : IEntityTypeConfiguration<CustomerCommunication>
{
    public void Configure(EntityTypeBuilder<CustomerCommunication> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Type)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.Subject)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.Content)
            .IsRequired();

        builder.Property(c => c.Direction)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.SentBy)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Status)
            .HasMaxLength(20);

        builder.Property(c => c.ErrorMessage)
            .HasMaxLength(1000);

        builder.HasOne(c => c.Customer)
            .WithMany()
            .HasForeignKey(c => c.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class CustomerDocumentConfiguration : IEntityTypeConfiguration<CustomerDocument>
{
    public void Configure(EntityTypeBuilder<CustomerDocument> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.DocumentName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.FileUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(d => d.FileType)
            .HasMaxLength(100);

        builder.Property(d => d.Type)
            .IsRequired();
    }
}

public sealed class CustomerNoteConfiguration : IEntityTypeConfiguration<CustomerNote>
{
    public void Configure(EntityTypeBuilder<CustomerNote> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Note)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(n => n.Type)
            .IsRequired();
    }
}