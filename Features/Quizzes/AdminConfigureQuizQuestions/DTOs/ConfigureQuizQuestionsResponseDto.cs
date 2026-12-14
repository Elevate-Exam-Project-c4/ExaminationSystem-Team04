using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;

public class ConfigureQuizQuestionsResponseDto
{
    public Guid QuizId { get; set; }
    public List<ConfigureQuizQuestionDto> Questions { get; set; } = [];
    public QuizReadinessDto? Readiness { get; set; }
    public bool ReadinessCheckCompleted { get; set; }
    public string? ReadinessError { get; set; }
}