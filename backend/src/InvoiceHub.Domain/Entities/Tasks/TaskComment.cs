
using InvoiceHub.Domain.Common;
using InvoiceHub.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceHub.Domain.Entities.Tasks
{

    /// <summary>
    /// Represents a comment on a task
    /// </summary>
    public class TaskComment : BaseEntity
    {
        [Required]
        public Guid TaskId { get; set; }

        [ForeignKey("TaskId")]
        public TaskItem Task { get; set; }

        [Required]
        [StringLength(2000)]
        public string Comment { get; set; }

        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
    }
}