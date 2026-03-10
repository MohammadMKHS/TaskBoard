using System.ComponentModel.DataAnnotations;

namespace TaskBoard.ViewModels
{
    public class ProjectFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(100)]
        [Display(Name = "Project Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please add a description")]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}