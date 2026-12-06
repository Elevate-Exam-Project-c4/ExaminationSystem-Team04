namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.ViewModels
{
    public class AttemptQuestionOptionViewModel
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
    }
}
