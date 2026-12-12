using exam_system.Features.Attempts.ReviewAttempt.DTOs;

namespace exam_system.Features.Attempts.ReviewAttempt.ViewModels;

public class AttemptReviewViewModel
{
    public int TotalQuestions { get; set; }
    public int AnsweredCount { get; set; }
    public int UnAsweredCount { get; set; }

    public List<ReviewQuestionViewModel> ReviewQuestion { get; set; } = [];
}
