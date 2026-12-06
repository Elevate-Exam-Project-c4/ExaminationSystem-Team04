using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Shared.QuizSettingsRequest;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Validators;

public sealed class UpdateQuizValidator : QuizSettingsValidator<UpdateQuizCommand>
{
    public UpdateQuizValidator()
    {
        RuleFor(command => command.DiplomaId)
            .NotEmpty()
            .WithMessage("Diploma ID is required.");

        RuleFor(command => command.QuizId)
            .NotEmpty()
            .WithMessage("Quiz ID is required.");
    }
}
