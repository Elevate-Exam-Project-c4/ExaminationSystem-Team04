using System.ComponentModel.DataAnnotations;

namespace exam_system.Features.Quizzes.AdminManageOptions.ViewModels
{

    public class ToCreateOptionViewModel
    {
        [Required]
        [MinLength(2)]
        public string Text {  get; set; } = string.Empty;
    }
}
