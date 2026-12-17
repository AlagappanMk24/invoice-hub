using System.ComponentModel.DataAnnotations;

namespace InvoiceHub.Application.DTOs.Tasks.Requests
{
    public class CreateTaskCommentDto
    {
        [Required]
        [StringLength(2000)]
        public string Comment { get; set; }
    }
}