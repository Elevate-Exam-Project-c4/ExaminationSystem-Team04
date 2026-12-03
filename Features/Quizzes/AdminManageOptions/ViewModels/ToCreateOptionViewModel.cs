using System.ComponentModel.DataAnnotations;

namespace exam_system.Features.Quizzes.AdminManageOptions.ViewModels
{

    public class ToCreateOptionViewModel
    {
        [Required]
       
        public string Text {  get; set; } = string.Empty;
    }
}
