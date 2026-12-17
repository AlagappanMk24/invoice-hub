namespace InvoiceHub.Application.DTOs.Authorization.Requests;
public class PermissionDto
{
    public int Id { get; set; }
    public string EntityName { get; set; }
    public string Action { get; set; }
}
