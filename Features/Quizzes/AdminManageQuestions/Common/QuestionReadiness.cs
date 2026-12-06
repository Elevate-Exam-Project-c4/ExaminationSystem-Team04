using exam_system.Domain.Entities.Questions;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Common
{
    public class QuestionReadiness
    {
        public static bool IsConfigured(Question question)
        {
            // Get active QuestionOptions only
            var activeOptions = question.QuestionOptions
                .Where(qo =>
                    !qo.IsDeleted &&
                    qo.Option != null &&
                    !qo.Option.IsDeleted)
                .ToList();

            // At least two active options
            if (activeOptions.Count < 2)
                return false;

            // Option IDs must be unique
            if (activeOptions.Select(x => x.OptionId).Distinct().Count()
                != activeOptions.Count)
                return false;

            // Option texts must be unique (ignore case and surrounding spaces)
            var distinctTexts = activeOptions
                .Select(x => x.Option.Text.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            if (distinctTexts != activeOptions.Count)
                return false;

            // Exactly one correct answer
            if (activeOptions.Count(x => x.IsCorrect) != 1)
                return false;

            // Order positions must not be negative or duplicated
            if (activeOptions.Any(x => x.OrderIndex < 0))
                return false;

            if (activeOptions.Select(x => x.OrderIndex).Distinct().Count()
                != activeOptions.Count)
                return false;

            return true;
        }
    }
}
