namespace exam_system.Features.Quizzes.AdminManageQuestions.DTOs
{
    public class QuestionQuizUsageDto
    {
        public Guid QuizId { get; set; }

        public string QuizTitle { get; set; } = null!;

        public string QuizStatus { get; set; } = null!;

        public int OrderIndex { get; set; }
    }
}
