
namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs
{
    public class ConfigureQuizQuestionsResponseDto
    {
        public Guid QuizId { get; set; }

        public List<ConfigureQuizQuestionDto> Questions { get; set; }
            = new();

        public bool IsReadinessAvailable { get; set; }

        public bool IsReadyForPublication { get; set; }
    }
}
