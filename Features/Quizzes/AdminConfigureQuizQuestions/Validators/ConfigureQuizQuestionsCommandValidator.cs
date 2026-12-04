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
                .NotNull()
                .WithMessage("Questions list is required.");

            RuleForEach(x => x.Questions)
                .ChildRules(question =>
                {
                    question.RuleFor(x => x.QuestionId)
                        .NotEmpty()
                        .WithMessage("Question ID is required.");

                    question.RuleFor(x => x.OrderIndex)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage("Order index cannot be negative.");
                });

            RuleFor(x => x.Questions)
                .Must(HaveUniqueQuestionIds)
                .WithMessage("Duplicate question IDs are not allowed.");

            RuleFor(x => x.Questions)
                .Must(HaveUniqueOrderIndexes)
                .WithMessage("Duplicate order indexes are not allowed.");
        }

        private static bool HaveUniqueQuestionIds(
            List<DTOs.ConfigureQuizQuestionDto>? questions)
        {
            if (questions is null)
                return true;

            return questions
                .Select(x => x.QuestionId)
                .Distinct()
                .Count() == questions.Count;
        }

        private static bool HaveUniqueOrderIndexes(
            List<DTOs.ConfigureQuizQuestionDto>? questions)
        {
            if (questions is null)
                return true;

            return questions
                .Select(x => x.OrderIndex)
                .Distinct()
                .Count() == questions.Count;
        }
    }
}