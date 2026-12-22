namespace exam_system.Features.Attempts.GetAttemptResults.ViewModels
{
    public class ResultOptionViewModel
    {
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public bool IsSelected { get; set; }
    }
}
