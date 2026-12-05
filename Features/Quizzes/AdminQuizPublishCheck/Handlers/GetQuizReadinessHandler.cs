
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Handlers;

public class GetQuizReadinessHandler
    : IRequestHandler<GetQuizReadinessQuery, RequestResponse<QuizReadinessDto>>
{
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;

    public GetQuizReadinessHandler(
        IGenericRepository<Quiz, Guid> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<QuizReadinessDto>> Handle(
        GetQuizReadinessQuery request,
        CancellationToken cancellationToken)
    {
        // Read only the data required for readiness validation.
        var quiz = await _quizRepository
            .GetQueryable()
            .AsNoTracking()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted)
            .Select(q => new
            {
                q.Id,
                q.DurationMintues,
                q.PassScore,
                q.MaxAttempts,
                q.StartDate,
                q.EndDate,

                Questions = q.QuizQuestions
                    .Where(qq => !qq.IsDeleted)
                    .Select(qq => new
                    {
                        qq.QuestionId,
                        qq.OrderIndex,

                        QuestionExists = qq.Question != null,
                        QuestionDeleted = qq.Question != null
                            && qq.Question.IsDeleted,

                        Text = qq.Question != null
                            ? qq.Question.Text
                            : null,

                        Choices = qq.Question.QuestionOptions
                            .Where(qo => !qo.IsDeleted)
                            .Select(qo => new
                            {
                                qo.OptionId,
                                qo.OrderIndex,
                                qo.IsCorrect,

                                OptionExists = qo.Option != null,
                                OptionDeleted = qo.Option != null
                                    && qo.Option.IsDeleted,

                                Text = qo.Option != null
                                    ? qo.Option.Text
                                    : null
                            })
                            .ToList()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Check if Quiz exists.
        if (quiz == null)
        {
            return RequestResponse<QuizReadinessDto>.Fail(404);
        }

        // Prepare readiness result.
        var result = new QuizReadinessDto
        {
            QuizId = quiz.Id
        };

        // 1. Validate Quiz Settings

        AddCheck(
            result,
            "Quiz Duration",
            quiz.DurationMintues > 0,
            quiz.DurationMintues > 0
                ? "Quiz duration is valid."
                : "Quiz duration must be greater than zero."
        );

        AddCheck(
            result,
            "Pass Score",
            quiz.PassScore >= 0 && quiz.PassScore <= 100,
            quiz.PassScore >= 0 && quiz.PassScore <= 100
                ? "Pass score is valid."
                : "Pass score must be between 0 and 100."
        );

        AddCheck(
            result,
            "Maximum Attempts",
            quiz.MaxAttempts == null || quiz.MaxAttempts > 0,
            quiz.MaxAttempts == null || quiz.MaxAttempts > 0
                ? "Maximum attempts is valid."
                : "Maximum attempts must be greater than zero or null."
        );

        // 2. Validate Quiz Dates

        bool hasStartDate = quiz.StartDate != default;
        bool hasEndDate = quiz.EndDate != default;

        AddCheck(
            result,
            "Required Dates",
            hasStartDate && hasEndDate,
            hasStartDate && hasEndDate
                ? "Start date and end date are provided."
                : "Start date and end date are required."
        );

        AddCheck(
            result,
            "Date Range",
            hasStartDate && hasEndDate
                && quiz.EndDate > quiz.StartDate,
            hasStartDate && hasEndDate
                && quiz.EndDate > quiz.StartDate
                ? "End date is later than start date."
                : "End date must be later than start date."
        );

        // 3. Validate Assigned Questions

        // The projection already excludes soft-deleted assignment links.
        var activeQuestionLinks = quiz.Questions;

        AddCheck(
            result,
            "Assigned Questions",
            activeQuestionLinks.Count > 0,
            activeQuestionLinks.Count > 0
                ? "The quiz has at least one assigned question."
                : "The quiz must have at least one active assigned question."
        );

        // Check for missing or deleted questions.
        var invalidQuestionLinks = activeQuestionLinks
            .Where(q =>
                !q.QuestionExists ||
                q.QuestionDeleted)
            .ToList();

        AddCheck(
            result,
            "Question Validity",
            invalidQuestionLinks.Count == 0,
            invalidQuestionLinks.Count == 0
                ? "All assigned questions are active."
                : "One or more assigned questions are missing or deleted."
        );

        // Only valid active questions are checked further.
        var activeQuestions = activeQuestionLinks
            .Where(q =>
                q.QuestionExists &&
                !q.QuestionDeleted)
            .ToList();

        // Check question text.
        bool allQuestionsHaveText = activeQuestions
            .All(q => !string.IsNullOrWhiteSpace(q.Text));

        AddCheck(
            result,
            "Question Content",
            allQuestionsHaveText,
            allQuestionsHaveText
                ? "All assigned questions have valid text."
                : "One or more assigned questions have empty text."
        );

        // Validate question positions.
        bool questionPositionsAreValid = activeQuestionLinks
            .All(q => q.OrderIndex >= 0);

        AddCheck(
            result,
            "Question Positions",
            questionPositionsAreValid,
            questionPositionsAreValid
                ? "All question positions are non-negative."
                : "Question positions cannot be negative."
        );

        // Check duplicate question positions.
        bool questionPositionsAreUnique =
            activeQuestionLinks
                .Select(q => q.OrderIndex)
                .Distinct()
                .Count() == activeQuestionLinks.Count;

        AddCheck(
            result,
            "Duplicate Question Positions",
            questionPositionsAreUnique,
            questionPositionsAreUnique
                ? "All question positions are unique."
                : "Duplicate question positions were found."
        );

        // Check duplicate question assignments.
        bool questionIdsAreUnique =
            activeQuestionLinks
                .Select(q => q.QuestionId)
                .Distinct()
                .Count() == activeQuestionLinks.Count;

        AddCheck(
            result,
            "Duplicate Question Assignments",
            questionIdsAreUnique,
            questionIdsAreUnique
                ? "No question is assigned more than once."
                : "The same question is assigned more than once."
        );

        
        // 4. Validate Choices for Each Active Question

        foreach (var question in activeQuestions)
        {
            var questionName = $"Question {question.QuestionId}";

            // The projection already excludes soft-deleted choice links.
            var activeChoiceLinks = question.Choices;

            // Check for missing or deleted Options.
            var invalidChoiceLinks = activeChoiceLinks
                .Where(choice =>
                    !choice.OptionExists ||
                    choice.OptionDeleted)
                .ToList();

            AddCheck(
                result,
                $"{questionName} - Choice Validity",
                invalidChoiceLinks.Count == 0,
                invalidChoiceLinks.Count == 0
                    ? "All linked choices are active."
                    : "One or more linked choices are missing or deleted."
            );

            // Only valid active choices are checked further.
            var activeChoices = activeChoiceLinks
                .Where(choice =>
                    choice.OptionExists &&
                    !choice.OptionDeleted)
                .ToList();

            // At least two active choices.
            AddCheck(
                result,
                $"{questionName} - Minimum Choices",
                activeChoices.Count >= 2,
                activeChoices.Count >= 2
                    ? "The question has at least two active choices."
                    : "The question must have at least two active choices."
            );

            // Distinct Option IDs.
            bool distinctOptionIds =
                activeChoices
                    .Select(choice => choice.OptionId)
                    .Distinct()
                    .Count() == activeChoices.Count;

            AddCheck(
                result,
                $"{questionName} - Unique Choice IDs",
                distinctOptionIds,
                distinctOptionIds
                    ? "All choice IDs are unique."
                    : "Duplicate choice IDs were found."
            );

            // Distinct choice texts (case-insensitive).
            bool allChoiceTextsHaveValue = activeChoices
                .All(choice =>
                    !string.IsNullOrWhiteSpace(choice.Text));

            bool distinctChoiceTexts =
                allChoiceTextsHaveValue &&
                activeChoices
                    .Select(choice => choice.Text!.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == activeChoices.Count;

            AddCheck(
                result,
                $"{questionName} - Unique Choice Text",
                distinctChoiceTexts,
                distinctChoiceTexts
                    ? "All choice texts are non-empty and unique."
                    : "Choice texts must be non-empty and unique."
            );

            // Exactly one correct answer.
            int correctAnswersCount =
                activeChoices.Count(choice => choice.IsCorrect);

            AddCheck(
                result,
                $"{questionName} - Correct Answer",
                correctAnswersCount == 1,
                correctAnswersCount == 1
                    ? "The question has exactly one correct answer."
                    : "The question must have exactly one correct answer."
            );

            // Non-negative choice positions.
            bool choicePositionsAreValid =
                activeChoices.All(choice => choice.OrderIndex >= 0);

            AddCheck(
                result,
                $"{questionName} - Choice Positions",
                choicePositionsAreValid,
                choicePositionsAreValid
                    ? "All choice positions are non-negative."
                    : "Choice positions cannot be negative."
            );

            // Unique choice positions.
            bool choicePositionsAreUnique =
                activeChoices
                    .Select(choice => choice.OrderIndex)
                    .Distinct()
                    .Count() == activeChoices.Count;

            AddCheck(
                result,
                $"{questionName} - Duplicate Choice Positions",
                choicePositionsAreUnique,
                choicePositionsAreUnique
                    ? "All choice positions are unique."
                    : "Duplicate choice positions were found."
            );
        }

        // 5. Calculate Final Readiness

        result.IsReady = result.Checks.All(check => check.Passed);

        return RequestResponse<QuizReadinessDto>.OK(result, 200);
    }

    private static void AddCheck(
        QuizReadinessDto result,
        string name,
        bool passed,
        string message)
    {
        result.Checks.Add(new ReadinessCheckDto
        {
            Name = name,
            Passed = passed,
            Message = message
        });
    }
}
