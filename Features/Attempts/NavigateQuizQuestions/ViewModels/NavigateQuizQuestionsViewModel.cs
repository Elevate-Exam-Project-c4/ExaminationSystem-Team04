using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.ViewModels;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.ViewModels;

public class NavigateQuizQuestionsViewModel
{
    public bool PositionUpdated { get; set; }
    public bool QuestionReadCompleted { get; set; }
    public string? ReadError { get; set; }
    public CurrentAttemptQuestionViewModel? Question { get; set; }
}
