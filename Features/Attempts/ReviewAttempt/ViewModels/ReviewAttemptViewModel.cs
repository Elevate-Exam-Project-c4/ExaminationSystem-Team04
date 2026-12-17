using exam_system.Features.Attempts.ReviewAttempt.DTOs;

namespace exam_system.Features.Attempts.ReviewAttempt.ViewModels
{
    public class ReviewAttemptViewModel
    {
        public Guid AttemptId { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredCount { get; set; }
        public int UnAnsweredCount { get; set; }
        public List<ReviewAttemptQuestionViewModel> Questions { get; set; } = [];
    }
}
