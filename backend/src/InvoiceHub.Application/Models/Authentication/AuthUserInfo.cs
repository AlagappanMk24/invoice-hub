namespace InvoiceHub.Application.Models.Authentication
{
    public sealed record AuthUserInfo(
      Guid Id,
      string Email,
      string FullName,
      string Role,
      IReadOnlyList<string> Roles);
}