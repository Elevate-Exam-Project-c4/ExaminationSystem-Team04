namespace exam_system.Features.Quizzes.AdminManageQuestions.DTOs
{
    public class QuestionDetailsDto
    {
        public Guid Id { get; set; }
        public string Text { get; set; } 
        public string? Explaination { get; set; }
    }
}
