using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Email.Requests;

public class EmailSettingsDto
{
    [Required]
    [EmailAddress]
    public string FromEmail { get; set; }
    public int CompanyId { get; set; }
}