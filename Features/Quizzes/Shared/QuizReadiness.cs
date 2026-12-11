using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Features.Quizzes.Shared;

public static class QuizReadiness
{
    public static IReadOnlyList<string> GetFailures(Quiz quiz)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(quiz.Title) || quiz.Title.Trim().Length is < 3 or > 200)
            failures.Add("Title must be between 3 and 200 characters after trimming.");

        if (quiz.StartDate >= quiz.EndDate)
            failures.Add("End date must be later than start date.");

        if (quiz.DurationMintues <= 0)
            failures.Add("Duration must be greater than zero.");

        if (quiz.PassScore is < 0m or > 100m)
            failures.Add("Pass score must be between 0 and 100.");

        if (quiz.MaxAttempts is <= 0)
            failures.Add("Maximum attempts must be greater than zero when specified.");

        var activeMemberships = quiz.QuizQuestions.Where(membership => !membership.IsDeleted).ToList();
        if (activeMemberships.Count == 0)
        {
            failures.Add("At least one active question must be assigned.");
        }
        else
        {
            foreach (var membership in activeMemberships)
            {
                var question = membership.Question;
                if (question is null || question.IsDeleted)
                {
                    failures.Add("Every assigned question must be active.");
                    continue;
                }

                var activeOptions = question.QuestionOptions
                    .Where(option => !option.IsDeleted && option.Option is not null && !option.Option.IsDeleted)
                    .ToList();

                if (activeOptions.Count < 2)
                    failures.Add("Every assigned question must have at least two active options.");

                if (activeOptions.Count(option => option.IsCorrect) != 1)
                    failures.Add("Every assigned question must have exactly one active correct option.");
            }
        }

        return failures;
    }
}
