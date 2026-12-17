using InvoiceHub.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceHub.Infrastructure.Persistence.Configurations
{
    public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.EntityName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Action)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(p => new { p.EntityName, p.Action })
                .IsUnique();

            builder.HasMany(p => p.RoleMenuPermissions)
                .WithOne(rmp => rmp.Permission)
                .HasForeignKey(rmp => rmp.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class RoleMenuPermissionConfiguration : IEntityTypeConfiguration<RoleMenuPermission>
    {
        public void Configure(EntityTypeBuilder<RoleMenuPermission> builder)
        {
            builder.HasKey(rmp => rmp.Id);

            builder.Property(rmp => rmp.RoleId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(rmp => rmp.MenuName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(rmp => rmp.IsEnabled)
                .IsRequired();

            builder.HasIndex(rmp => new { rmp.RoleId, rmp.MenuName, rmp.PermissionId })
                .IsUnique();
        }
    }
}