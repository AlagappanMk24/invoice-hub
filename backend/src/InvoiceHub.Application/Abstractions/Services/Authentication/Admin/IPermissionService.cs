using System.Security.Claims;

namespace InvoiceHub.Application.Abstractions.Services.Authentication.Admin
{
    public interface IPermissionService
    {
        Task<bool> UserHasPermissionAsync(ClaimsPrincipal user, string permission);
        Task<IEnumerable<string>> GetPermissionsForUserAsync(ClaimsPrincipal user);
        Task<IEnumerable<string>> GetPermissionsForRoleAsync(string roleName);
        Task AddPermissionToRoleAsync(string roleName, string permission);
        Task RemovePermissionFromRoleAsync(string roleName, string permission);
        Task SeedDefaultPermissionsAsync();
    }
}