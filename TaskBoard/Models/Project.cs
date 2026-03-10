using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Project Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please add a description")]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}