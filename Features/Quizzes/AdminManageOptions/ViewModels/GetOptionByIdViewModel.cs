namespace exam_system.Features.Quizzes.AdminManageOptions.ViewModels
{
    public class GetOptionByIdViewModel
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
