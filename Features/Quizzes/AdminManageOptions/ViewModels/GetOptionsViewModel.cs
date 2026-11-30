namespace exam_system.Features.Quizzes.AdminManageOptions.ViewModels
{
    public class GetOptionsViewModel
    {
        public IEnumerable<GetOptionByIdViewModel> Options { get; set; } = [];
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}
