using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Validators;

public class ConfigureQuizQuestionsValidator
    : AbstractValidator<ConfigureQuizQuestionsCommand>
{
    public ConfigureQuizQuestionsValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithMessage("Quiz ID is required.");

        RuleFor(x => x.Questions)
            .Cascade(CascadeMode.Stop)
            .NotNull()
                .WithMessage("Questions list is required.")
            .Must(items => items.All(item => item is not null))
                .WithMessage("Questions cannot contain null items.")
            .Must(items => items.Select(q => q.QuestionId).Distinct().Count() == items.Count)
                .WithMessage("Duplicate question IDs are not allowed.")
            .Must(items => items.Select(q => q.OrderIndex).Distinct().Count() == items.Count)
                .WithMessage("Duplicate order indexes are not allowed.");

        When(x => x.Questions is not null, () =>
        {
            RuleForEach(x => x.Questions)
                .Where(item => item is not null)
                .ChildRules(question =>
                {
                    question.RuleFor(x => x.QuestionId)
                        .NotEmpty()
                        .WithMessage("Question ID is required.");

                    question.RuleFor(x => x.OrderIndex)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage("Order index cannot be negative.");
                });
        });
    }
}