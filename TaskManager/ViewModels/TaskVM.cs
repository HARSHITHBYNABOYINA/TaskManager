using System.ComponentModel.DataAnnotations;

namespace TaskManager.ViewModels
{
    public class TaskCreateVM
    {
        [Required, MaxLength(200)]
        [Display(Name = "Task Name")]
        public string TaskName { get; set; } = string.Empty;
    }

    public class TaskEditVM
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Task Name")]
        public string TaskName { get; set; } = string.Empty;
    }
}
