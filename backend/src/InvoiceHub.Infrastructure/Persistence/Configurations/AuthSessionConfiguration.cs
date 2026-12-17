using InvoiceHub.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class AuthSessionConfiguration : IEntityTypeConfiguration<AuthSessionRecord>
{
    public void Configure(EntityTypeBuilder<AuthSessionRecord> builder)
    {
        builder.ToTable("AuthSessions");
        builder.HasKey(session => session.Id);

        builder.Property(session => session.AccessTokenHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(session => session.RefreshTokenHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(session => session.CreatedIpAddress)
            .HasMaxLength(64);

        builder.Property(session => session.UserAgent)
            .HasMaxLength(512);

        builder.HasIndex(session => session.AccessTokenHash)
            .IsUnique();

        builder.HasIndex(session => session.RefreshTokenHash)
            .IsUnique();

        builder.HasIndex(session => session.UserId);
    }
}