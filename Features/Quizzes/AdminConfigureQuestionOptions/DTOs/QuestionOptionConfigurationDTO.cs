namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs
{
    public class QuestionOptionConfigurationDTO
    {
        public Guid OptionId { get; set; }
        public bool IsCorrect { get; set; } 
        public int OrderIndex { get; set; }


    }
}
