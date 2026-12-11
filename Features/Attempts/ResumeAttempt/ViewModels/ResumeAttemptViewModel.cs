using exam_system.Features.Attempts.ResumeAttempt.DTOs;

namespace exam_system.Features.Attempts.ResumeAttempt.ViewModels
{
    public class ResumeAttemptViewModel
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public DateTime AttemptStartDate { get; set; }
        public DateTime AttemptDeadline { get; set; }
        public DateTime ServerTimeUtc { get; set; }
        public int DurationMinutes { get; set; }
        public int CurrentQuestionIndex { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public bool CanGoPrevious { get; set; }
        public bool CanGoNext { get; set; }
        public int NavigationVersion { get; set; }
        public int AnswerRevision { get; set; }
        public ResumeCurrentQuestionDTO CurrentQuestion { get; set; }
    }
}
