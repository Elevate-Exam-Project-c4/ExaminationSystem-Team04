namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;

public class QuizReadinessDto
{
    public Guid QuizId { get; set; }

    public bool IsReady { get; set; }

    public List<ReadinessCheckDto> Checks { get; set; } = new();
}
