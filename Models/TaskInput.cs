using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class TaskInput
    {
        [Required, StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = "";

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateOnly DueDate { get; set; }

        [Required, EnumDataType(typeof(Priority))]
        public Priority Priority { get; set; }

        [Required, EnumDataType(typeof(Status))]
        public Status Status { get; set; }
    }
}