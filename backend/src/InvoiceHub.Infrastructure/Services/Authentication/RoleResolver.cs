using InvoiceHub.Application.Common.Constants;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public static class RoleResolver
{
    public static IReadOnlyList<string> NormalizeRoles(IEnumerable<string> roles, string fallbackRole)
    {
        var distinctRoles = roles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return distinctRoles.Length > 0 ? distinctRoles : [fallbackRole];
    }

    public static string GetPrimaryRole(IReadOnlyList<string> roles, string fallbackRole)
    {
        if (roles.Contains(AppConstants.Role_Admin_Super, StringComparer.OrdinalIgnoreCase))
            return AppConstants.Role_Admin_Super;

        if (roles.Contains(AppConstants.Role_Admin, StringComparer.OrdinalIgnoreCase))
            return AppConstants.Role_Admin;

        if (roles.Contains(AppConstants.Role_Customer, StringComparer.OrdinalIgnoreCase))
            return AppConstants.Role_Customer;

        return roles.FirstOrDefault() ?? fallbackRole;
    }
}