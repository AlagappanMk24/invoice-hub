using InvoiceHub.Domain.Common;

namespace InvoiceHub.Domain.Entities.Settings
{
    public class Permission : BaseEntity
    {
        public string EntityName { get; set; } // e.g., Orders, Invoices
        public string Action { get; set; } // e.g., View, Create
        public ICollection<RoleMenuPermission> RoleMenuPermissions { get; set; }
    }
    public class RoleMenuPermission : BaseEntity
    {
        public Guid RoleId { get; set; } // AspNetRoles Id
        public string MenuName { get; set; } // e.g., Orders
        public Guid PermissionId { get; set; }
        public bool IsEnabled { get; set; }
        public Permission Permission { get; set; }
    }
}
