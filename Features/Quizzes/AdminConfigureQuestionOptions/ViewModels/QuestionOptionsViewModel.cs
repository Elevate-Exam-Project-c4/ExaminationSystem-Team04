using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels
{
    public class QuestionOptionsViewModel

    {
      public Guid QuestionId { get; set; }
    public IEnumerable<QuestionOptionItemViewModel> Choices { get; set; } = [];
   }
}
