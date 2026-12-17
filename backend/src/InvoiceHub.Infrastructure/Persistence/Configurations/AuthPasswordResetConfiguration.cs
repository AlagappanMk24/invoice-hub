using InvoiceHub.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class AuthPasswordResetConfiguration : IEntityTypeConfiguration<AuthPasswordResetRecord>
{
    public void Configure(EntityTypeBuilder<AuthPasswordResetRecord> builder)
    {
        builder.ToTable("AuthPasswordResets");
        builder.HasKey(reset => reset.Id);

        builder.Property(reset => reset.TokenHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.HasIndex(reset => reset.TokenHash)
            .IsUnique();

        builder.HasIndex(reset => reset.UserId);
    }
}