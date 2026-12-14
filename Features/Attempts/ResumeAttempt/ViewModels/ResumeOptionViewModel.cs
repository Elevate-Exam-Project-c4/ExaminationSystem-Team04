namespace exam_system.Features.Attempts.ResumeAttempt.ViewModels
{
    public class ResumeOptionViewModel
    {
        public Guid OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
    }
}
