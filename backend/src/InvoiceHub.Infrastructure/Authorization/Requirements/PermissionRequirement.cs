using Microsoft.AspNetCore.Authorization;

namespace InvoiceHub.Infrastructure.Authorization.Requirements
{
    public class PermissionRequirement(string permission) : IAuthorizationRequirement
    {
        public string Permission { get; } = permission;
    }
}