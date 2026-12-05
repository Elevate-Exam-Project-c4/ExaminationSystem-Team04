namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs
{
    public class QuestionOptionItemDTO
    {
        public Guid OptionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int OrderIdex { get; set; }
        public bool IsCorrect { get; set; }


    }
}
