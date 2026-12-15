namespace exam_system.Features.Quizzes.AdminManageQuestions.DTOs
{
    public class QuestionDetailsDto
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = null!;
        public string? Explaination { get; set; }
        public int UsageCount { get; set; }

        public bool IsConfigured { get; set; }

        public List<QuestionQuizUsageDto> QuizUsages { get; set; }
            = new List<QuestionQuizUsageDto>();
    }
}
