namespace exam_system.Features.Quizzes.AdminManageQuestions.DTOs
{
    public class QuestionQuizUsageDto
    {
        public Guid QuizId { get; set; }

        public string QuizTitle { get; set; }

        public string QuizStatus { get; set; }

        public int OrderIndex { get; set; }
    }
}
