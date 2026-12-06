namespace exam_system.Features.Attempts.ViewCuurentAttemptQuestion.DTOs
{
    public class AttemptQuestionOptionDTO
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
    }
}
