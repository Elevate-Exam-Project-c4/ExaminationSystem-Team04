using exam_system.Common.Enums;

namespace exam_system.Features.Attempts.SubmitAttempt.ViewModels
{
    public class AttemptScoreSummaryViewModel
    {
        public Guid AttemptId { get; set; }
        public QuizAttemptStatus FinalStatus { get; set; }

        public decimal Score { get; set; }
        public bool IsPassed { get; set; }
        public decimal PassScoreSnapshot { get; set; }

        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public int UnansweredQuestions { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public decimal BestFinalizedScore { get; set; }

        public bool DetailedReviewAvailable { get; set; }
        public DateTime DetailedReviewReleaseAt { get; set; }
    }
}
