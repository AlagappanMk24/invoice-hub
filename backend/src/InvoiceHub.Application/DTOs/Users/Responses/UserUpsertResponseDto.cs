using InvoiceHub.Application.Common.Models;

namespace InvoiceHub.Application.DTOs.Users.Responses
{
    // VIEW MODEL - For UI presentation and form handling
    public class UserUpsertResponseDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CountryCode { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public Guid CompanyId { get; set; }
        public string? ProfileImageUrl { get; set; }
        public List<string> SelectedRoles { get; set; } = new List<string>();
        public List<SelectOptionDto>? CompanyList { get; set; }
        public List<SelectOptionDto>? RoleList { get; set; }
    }
}