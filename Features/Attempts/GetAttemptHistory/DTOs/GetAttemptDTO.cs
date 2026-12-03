using exam_system.Common.Enums;

namespace exam_system.Features.Attempts.GetAttemptHistory.DTOs;

public class GetAttemptDTO
{
    public Guid QuizId { get; set; }

    public string TitelQuiz { get; set; }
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
}
