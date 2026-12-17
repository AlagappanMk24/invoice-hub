namespace InvoiceHub.Application.Common.Models
{
    public class OperationContext
    {
        public Guid UserId { get; set; }
        public Guid? CompanyId { get; }
        public Guid? CustomerId { get; }
        public bool IsSuperAdmin { get; set; }
        public List<string> Roles { get; set; }

        // Helper properties
        public bool IsAuthenticated => UserId != Guid.Empty;
        public bool IsCompanyUser => CompanyId.HasValue && !IsSuperAdmin;
        public bool IsCustomerUser => CustomerId.HasValue && HasRole("Customer");
        public bool IsAdmin => HasRole("Admin");

        public OperationContext(
              Guid userId,
              Guid? companyId = null,
              Guid? customerId = null,
              bool isSuperAdmin = false,
              IEnumerable<string>? roles = null)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.", nameof(userId));

            if (companyId.HasValue && companyId.Value == Guid.Empty)
                throw new ArgumentException("CompanyId cannot be empty.", nameof(companyId));

            if (customerId.HasValue && customerId.Value == Guid.Empty)
                throw new ArgumentException("CustomerId cannot be empty.", nameof(customerId));

            UserId = userId;
            CompanyId = companyId;
            CustomerId = customerId;
            IsSuperAdmin = isSuperAdmin;
            Roles = roles?
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList()
                ?? [];
        }

        // Helper methods
        public bool HasRole(string role) =>
             !string.IsNullOrWhiteSpace(role) &&
             Roles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));

        public bool HasAnyRole(params string[] roles) =>
            roles.Any(HasRole);

        public bool CanAccessCompany(Guid companyId)
        {
            if (!IsAuthenticated || companyId == Guid.Empty)
                return false;

            if (IsSuperAdmin)
                return true;

            return IsCompanyUser && CompanyId == companyId;
        }

        public bool CanAccessCustomer(Guid customerId)
        {
            if (!IsAuthenticated || customerId == Guid.Empty)
                return false;

            if (IsSuperAdmin)
                return true;

            if (CustomerId.HasValue && CustomerId.Value == customerId)
                return true;

            return IsCompanyUser && IsAdmin;
        }

        public override string ToString() =>
            $"UserId: {UserId}, CompanyId: {CompanyId}, CustomerId: {CustomerId}, " +
            $"IsSuperAdmin: {IsSuperAdmin}, Roles: [{string.Join(",", Roles)}]";
    }
}