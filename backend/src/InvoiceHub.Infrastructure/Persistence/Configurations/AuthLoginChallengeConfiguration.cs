using InvoiceHub.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations;

public sealed class AuthLoginChallengeConfiguration : IEntityTypeConfiguration<AuthLoginChallengeRecord>
{
    public void Configure(EntityTypeBuilder<AuthLoginChallengeRecord> builder)
    {
        builder.ToTable("AuthLoginChallenges");
        builder.HasKey(challenge => challenge.Id);

        builder.Property(challenge => challenge.ChallengeTokenHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(challenge => challenge.OtpHash)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(challenge => challenge.OtpIdentifier)
            .HasMaxLength(254);

        builder.Property(challenge => challenge.LastAttemptIpAddress)
            .HasMaxLength(64);

        builder.HasIndex(challenge => challenge.ChallengeTokenHash)
            .IsUnique();

        builder.HasIndex(challenge => challenge.UserId);
    }
}