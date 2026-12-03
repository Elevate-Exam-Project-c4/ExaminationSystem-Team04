namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs
{
    public class QuestionOptionsDTO
    {
        public Guid QuestionId { get; set; }
        public IEnumerable<QuestionOptionItemDTO> Choices { get; set; } = [];
    }
}
