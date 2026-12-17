using InvoiceHub.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("AspNetUsers");
        builder.HasKey(user => user.Id);

        builder.Property(user => user.FullName)
            .HasMaxLength(120);

        builder.Property(user => user.ProfileImageUrl)
            .HasMaxLength(512);

        builder.Property(user => user.StreetAddress)
            .HasMaxLength(256);

        builder.Property(user => user.City)
            .HasMaxLength(100);

        builder.Property(user => user.State)
            .HasMaxLength(100);

        builder.Property(user => user.PostalCode)
            .HasMaxLength(32);

        builder.Property(user => user.CountryCode)
            .HasMaxLength(8);

        builder.HasIndex(user => user.CompanyId);
        builder.HasIndex(user => user.CustomerId);
    }
}