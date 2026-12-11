namespace exam_system.Features.Attempts.ResumeAttempt.ViewModels
{
    public class FinalizedAttemptViewModel
    {
        public Guid AttemptId { get; set; }

        public Guid QuizId { get; set; }

        public string QuizTitle { get; set; }

        public decimal AttemptScore { get; set; }

        public bool IsPassed { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
