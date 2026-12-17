using InvoiceHub.Domain.Entities.Companies;
using InvoiceHub.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations
{
    public sealed class EmailSettingsConfiguration : IEntityTypeConfiguration<EmailSettings>
    {
        public void Configure(EntityTypeBuilder<EmailSettings> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CompanyId)
                .IsRequired();

            builder.Property(e => e.FromEmail)
                .IsRequired()
                .HasMaxLength(256);

            builder.HasOne<Company>()
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}