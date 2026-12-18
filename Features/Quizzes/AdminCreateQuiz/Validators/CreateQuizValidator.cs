using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Shared.QuizSettingsRequest;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Validators;

public sealed class CreateQuizValidator : QuizSettingsValidator<CreateQuizCommand>
{
    public CreateQuizValidator()
    {
        RuleFor(command => command.DiplomaId)
            .NotEmpty()
            .WithMessage("Diploma ID is required.");
    }
}
