using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Validators;

public class NavigateQuizQuestionsOrchestratorValidator
    : AbstractValidator<NavigateQuizQuestionsOrchestrator>
{
    public NavigateQuizQuestionsOrchestratorValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty()
            .WithMessage("The attempt id is required.");

        RuleFor(x => x.StudentId)
            .NotEmpty()
            .WithMessage("The student id is required.");

        RuleFor(x => x.CurrentQuestionId)
            .NotEmpty()
            .WithMessage("The current question id is required.");

        RuleFor(x => x.NavigationRevision)
            .GreaterThanOrEqualTo(0)
            .WithMessage("The navigation revision cannot be negative.");

        RuleFor(x => x.Direction)
            .IsInEnum()
            .WithMessage("The direction must be Next, Previous or GoTo.");

        RuleFor(x => x.TargetQuestionNumber)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The target question number is required for GoTo.")
            .GreaterThanOrEqualTo(1)
            .WithMessage("The target question number starts at 1.")
            .When(x => x.Direction == NavigationDirection.GoTo);
    }
}
