namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels
{
    public class QuestionOptionItemViewModel
    {
        public Guid OptionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public bool IsCorrect { get; set; }
    }
}
