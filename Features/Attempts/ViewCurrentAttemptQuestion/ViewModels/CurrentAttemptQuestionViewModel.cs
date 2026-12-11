using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.DTOs;

namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.ViewModels
{
    public class CurrentAttemptQuestionViewModel
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime ServerTime { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestionCount { get; set; }
        public int CurrentQuestionNumber { get; set; }
        public Guid CurrentQuestionId { get; set; }
        public string CurrentQuestionText { get; set; } = string.Empty;
        public List<AttemptQuestionOptionViewModel> Options { get; set; } = [];
        public Guid? SelectedOptionId { get; set; }
        public bool HasNextQuestion { get; set; }
        public bool HasPreviousQuestion { get; set; }

        public int NavigationRevision { get; set; }
        public int AnswerRevision { get; set; }
    }
}
