using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.AnswerQuestion.Validators;

public class AnswerQuestionOrchestratorValidator : AbstractValidator<AnswerQuestionOrchestrator>
{
    public AnswerQuestionOrchestratorValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty()
            .WithMessage("The attempt id is required.");

        RuleFor(x => x.StudentId)
            .NotEmpty()
            .WithMessage("The student id is required.");

        RuleFor(x => x.QuestionId)
            .NotEmpty()
            .WithMessage("The question id is required.");

        RuleFor(x => x.SelectedOptionId)
            .NotEqual(Guid.Empty)
            .When(x => x.SelectedOptionId.HasValue)
            .WithMessage("The selected option id is invalid.");

        RuleFor(x => x.NavigationRevision)
            .GreaterThanOrEqualTo(0)
            .WithMessage("The navigation revision cannot be negative.");

        RuleFor(x => x.AnswerRevision)
            .GreaterThanOrEqualTo(0)
            .WithMessage("The answer revision cannot be negative.");
    }
}
