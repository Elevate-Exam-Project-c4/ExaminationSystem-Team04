namespace exam_system.Features.Quizzes.AdminManageQuestions.Common
{
    public record UpdateQuestionRequest(
      string Text,
      string? Explaination
  );
}
