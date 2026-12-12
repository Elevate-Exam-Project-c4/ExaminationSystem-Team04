namespace exam_system.Features.Attempts.ReviewAttempt.DTOs
{
    public class AttemptReviewDTO
    {

        public int TotalQuestions { get; set; }
        public int AnsweredCount { get; set; }
        public int UnAsweredCount { get; set; }

        public List<ReviewQuestionDTO> ReviewQuestion { get; set; } = [];
    }
}