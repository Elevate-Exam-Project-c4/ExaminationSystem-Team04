using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Validators
{
    public class GetQuestionOptionsOrchestratorValidator : AbstractValidator<GetQuestionOptionsOrchestrator>
    {
        public GetQuestionOptionsOrchestratorValidator()
        {
            RuleFor(x => x.questionId).NotEmpty()
                .WithMessage("Question Id Is Required.");
        }
    }
}
