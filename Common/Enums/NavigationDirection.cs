namespace exam_system.Features.Attempts.NavigateQuizQuestions.Enums;

public enum NavigationDirection
{
    Next,
    Previous,
    // Jump to a specific question number (used when revisiting a question from Review).
    GoTo
}
