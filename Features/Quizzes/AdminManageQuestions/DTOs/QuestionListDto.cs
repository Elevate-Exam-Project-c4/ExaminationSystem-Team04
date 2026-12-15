namespace exam_system.Features.Quizzes.AdminManageQuestions.DTOs
{
    public class QuestionListDto
    {
        public Guid Id { get; set; }

        public string Text { get; set; } = null!;

        public string? Explaination { get; set; }
        public int UsageCount { get; set; }

        public bool IsConfigured { get; set; }
    }
}
