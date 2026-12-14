namespace exam_system.Features.Attempts.ResumeAttempt.DTOs
{
    public class ResumeCurrentQuestionDTO
    {
      public  Guid AttemptQuestionId { get; set; }
      public Guid? OriginalQuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public Guid? SavedSelectedOptionId { get; set; }
        public List<ResumeOptionDTO> Options { get; set; } = [];
    }
}
