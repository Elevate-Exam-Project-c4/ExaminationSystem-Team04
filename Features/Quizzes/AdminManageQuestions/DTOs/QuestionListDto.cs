namespace exam_system.Features.Quizzes.AdminManageQuestions.DTOs
{
    public class QuestionListDto
    {
        public Guid Id { get; set; }

        public string Text { get; set; }

        public string? Explanation { get; set; }
    }
}
