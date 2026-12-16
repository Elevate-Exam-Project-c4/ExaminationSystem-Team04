using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.DTOs;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.DTOs;


public class NavigateQuizQuestionsResultDto
{
    public bool PositionUpdated { get; set; }
    public bool QuestionReadCompleted { get; set; }
    public string? ReadError { get; set; }
    public CurrentAttemptQuestionDTO? Question { get; set; }
}
