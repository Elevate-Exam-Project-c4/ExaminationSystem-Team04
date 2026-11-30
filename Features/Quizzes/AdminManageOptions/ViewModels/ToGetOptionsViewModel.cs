namespace exam_system.Features.Quizzes.AdminManageOptions.ViewModels
{
    public class ToGetOptionsViewModel
    {
        
        public string? SearchTerm { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}
