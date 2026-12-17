using InvoiceHub.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class AuthOAuthStateConfiguration : IEntityTypeConfiguration<AuthOAuthStateRecord>
{
    public void Configure(EntityTypeBuilder<AuthOAuthStateRecord> builder)
    {
        builder.ToTable("AuthOAuthStates");
        builder.HasKey(state => state.Id);

        builder.Property(state => state.StateHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(state => state.Provider)
            .HasMaxLength(24)
            .IsRequired();

        builder.Property(state => state.ProtectedCodeVerifier)
            .HasMaxLength(2048)
            .IsRequired();

        builder.HasIndex(state => state.StateHash)
            .IsUnique();
    }
}