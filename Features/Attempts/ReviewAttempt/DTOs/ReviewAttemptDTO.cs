namespace exam_system.Features.Attempts.ReviewAttempt.DTOs
{
    public class ReviewAttemptDTO
    {
        public Guid AttemptId { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredCount { get; set; }
        public int UnAnsweredCount { get; set; }
        public List<ReviewAttemptQuestionDTO> Questions { get; set; } = [];

    }
}
