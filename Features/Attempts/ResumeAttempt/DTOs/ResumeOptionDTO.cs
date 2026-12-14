namespace exam_system.Features.Attempts.ResumeAttempt.DTOs
{
    public class ResumeOptionDTO
    {
       public Guid OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public  int OrderIndex { get; set; }
    }
}
