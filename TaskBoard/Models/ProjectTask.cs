using System.ComponentModel.DataAnnotations;
using TaskBoard.Models;

namespace TaskBoard.Models
{
    public enum TaskStatus
    {
        Todo,
        InProgress,
        Done
    }

    public class ProjectTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Task title is required")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.Todo;

        public int ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}