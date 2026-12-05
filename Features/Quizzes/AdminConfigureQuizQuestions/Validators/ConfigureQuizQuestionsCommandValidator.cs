
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Validators
{
    public class ConfigureQuizQuestionsCommandValidator
        : AbstractValidator<ConfigureQuizQuestionsCommand>
    {
        public ConfigureQuizQuestionsCommandValidator()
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
                .Must(HaveUniqueQuestionIds)
                .WithMessage("Duplicate question IDs are not allowed.")
                .Must(HaveUniqueOrderIndexes)
                .WithMessage("Duplicate order indexes are not allowed.");

            When(x => x.Questions is not null, () =>
            {

                // Validate each question in the list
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

        private static bool HaveUniqueQuestionIds(
    List<DTOs.ConfigureQuizQuestionDto>? questions)
        {
            if (questions is null || questions.Any(x => x is null))
                return false;

            return questions
                .Select(x => x.QuestionId)
                .Distinct()
                .Count() == questions.Count;
        }

        private static bool HaveUniqueOrderIndexes(
            List<DTOs.ConfigureQuizQuestionDto>? questions)
        {
            if (questions is null || questions.Any(x => x is null))
                return false;

            return questions
                .Select(x => x.OrderIndex)
                .Distinct()
                .Count() == questions.Count;
        }
    }
}
