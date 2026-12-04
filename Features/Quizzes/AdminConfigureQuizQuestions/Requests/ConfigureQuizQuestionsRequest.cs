using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Requests
{
    public class ConfigureQuizQuestionsRequest
    {

        public List<ConfigureQuizQuestionDto> Questions { get; set; }
            = new();
    }
}
