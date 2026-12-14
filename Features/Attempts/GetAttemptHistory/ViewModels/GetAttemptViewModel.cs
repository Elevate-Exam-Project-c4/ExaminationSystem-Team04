using exam_system.Common.Enums;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;

namespace exam_system.Features.Attempts.GetAttemptHistory.ViewModels;

public class GetAttemptViewModel
{
    public Guid AttemptId { get; set; }


    public Guid QuizId { get; set; }

    public string QuizTitleSnapShot { get; set; }
    public Guid DiplomaId { get; set; }
    public string TitelDiploma { get; set; }

    public QuizAttemptStatus Status { get; set; }

    public DateTime AttemptStartDate { get; set; }
    public DateTime? SubmittedAt { get; set; }


    public DateTime AttemptDeadline { get; set; }


    public decimal? AttemptScore { get; set; }
    public bool? IsPassed { get; set; }


    public decimal? BestScore { get; set; }

    public bool CanResume { get; set; }
    public bool CanReview { get; set; }
    public DateTime ReviewReleaseAt { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
