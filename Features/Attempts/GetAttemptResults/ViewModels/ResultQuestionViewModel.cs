namespace exam_system.Features.Attempts.GetAttemptResults.ViewModels
{
    public class ResultQuestionViewModel
    {
        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool IsCorrect { get; set; }
        public List<ResultOptionViewModel> Options { get; set; } = new();
    }
}
