using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Orchestrators;

public class GetQuizReadinessOrchestrator
{
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;

    public GetQuizReadinessOrchestrator(
        IGenericRepository<Quiz, Guid> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<QuizReadinessDto>> GetQuizReadinessAsync(
        Guid quizId,
        CancellationToken cancellationToken)
    {
        //  Get Quiz with all readiness-related data

        var quiz = await _quizRepository
            .GetQueryable()
            .AsNoTracking()
            .Where(q => q.Id == quizId && !q.IsDeleted)
            .Include(q => q.QuizQuestions)
                .ThenInclude(qq => qq.Question)
                    .ThenInclude(question => question.QuestionOptions)
                        .ThenInclude(qo => qo.Option)
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);

        //  Check if Quiz exists

        if (quiz == null)
        {
            return RequestResponse<QuizReadinessDto>.Fail(404);
        }

        //  Prepare readiness result

        var result = new QuizReadinessDto
        {
            QuizId = quiz.Id
        };

        void AddCheck(string name, bool passed, string message)
        {
            result.Checks.Add(new ReadinessCheckDto
            {
                Name = name,
                Passed = passed,
                Message = message
            });
        }

        //  Validate Quiz Settings

        AddCheck(
            "Quiz Duration",
            quiz.DurationMintues > 0,
            quiz.DurationMintues > 0
                ? "Quiz duration is valid."
                : "Quiz duration must be greater than zero."
        );

        AddCheck(
            "Pass Score",
            quiz.PassScore >= 0 && quiz.PassScore <= 100,
            quiz.PassScore >= 0 && quiz.PassScore <= 100
                ? "Pass score is valid."
                : "Pass score must be between 0 and 100."
        );

        AddCheck(
            "Maximum Attempts",
            quiz.MaxAttempts == null || quiz.MaxAttempts > 0,
            quiz.MaxAttempts == null || quiz.MaxAttempts > 0
                ? "Maximum attempts is valid."
                : "Maximum attempts must be greater than zero or null."
        );

        //  Validate Quiz Dates

        bool hasStartDate = quiz.StartDate != default;

        bool hasEndDate = quiz.EndDate != default;

        AddCheck(
            "Required Dates",
            hasStartDate && hasEndDate,
            hasStartDate && hasEndDate
                ? "Start date and end date are provided."
                : "Start date and end date are required."
        );

        AddCheck(
            "Date Range",
            hasStartDate && hasEndDate &&
            quiz.EndDate > quiz.StartDate,
            hasStartDate && hasEndDate &&
            quiz.EndDate > quiz.StartDate
                ? "End date is later than start date."
                : "End date must be later than start date."
        );

        //  Validate Assigned Questions

        var allQuestionLinks = quiz.QuizQuestions.ToList();

        // Deleted assignment links are invalid.

        var deletedQuestionLinks = allQuestionLinks
            .Where(qq => qq.IsDeleted)
            .ToList();

        AddCheck(
            "Deleted Question Assignments",
            deletedQuestionLinks.Count == 0,
            deletedQuestionLinks.Count == 0
                ? "No deleted question assignments were found."
                : "The quiz contains deleted question assignment links."
        );

        // Only active assignment links are considered.

        var activeQuestionLinks = allQuestionLinks
            .Where(qq => !qq.IsDeleted)
            .ToList();

        AddCheck(
            "Assigned Questions",
            activeQuestionLinks.Count > 0,
            activeQuestionLinks.Count > 0
                ? "The quiz has at least one assigned question."
                : "The quiz must have at least one active assigned question."
        );

        // Check deleted or missing questions.

        var invalidQuestionLinks = activeQuestionLinks
            .Where(qq =>
                qq.Question == null ||
                qq.Question.IsDeleted)
            .ToList();

        AddCheck(
            "Question Validity",
            invalidQuestionLinks.Count == 0,
            invalidQuestionLinks.Count == 0
                ? "All assigned questions are active."
                : "One or more assigned questions are missing or deleted."
        );

        // Only valid active questions will be checked further.

        var activeQuestions = activeQuestionLinks
            .Where(qq =>
                qq.Question != null &&
                !qq.Question.IsDeleted)
            .ToList();

        // Check question text.

        bool allQuestionsHaveText = activeQuestions
            .All(qq => !string.IsNullOrWhiteSpace(qq.Question.Text));

        AddCheck(
            "Question Content",
            allQuestionsHaveText,
            allQuestionsHaveText
                ? "All assigned questions have valid text."
                : "One or more assigned questions have empty text."
        );

        //  Validate Question Positions

        bool questionPositionsAreValid = activeQuestionLinks
            .All(qq => qq.OrderIndex >= 0);

        AddCheck(
            "Question Positions",
            questionPositionsAreValid,
            questionPositionsAreValid
                ? "All question positions are non-negative."
                : "Question positions cannot be negative."
        );

        bool questionPositionsAreUnique =
            activeQuestionLinks
                .Select(qq => qq.OrderIndex)
                .Distinct()
                .Count() == activeQuestionLinks.Count;

        AddCheck(
            "Duplicate Question Positions",
            questionPositionsAreUnique,
            questionPositionsAreUnique
                ? "All question positions are unique."
                : "Duplicate question positions were found."
        );

        // Check duplicate question assignments.

        bool questionIdsAreUnique =
            activeQuestionLinks
                .Select(qq => qq.QuestionId)
                .Distinct()
                .Count() == activeQuestionLinks.Count;

        AddCheck(
            "Duplicate Question Assignments",
            questionIdsAreUnique,
            questionIdsAreUnique
                ? "No question is assigned more than once."
                : "The same question is assigned more than once."
        );

        //  Validate Each Assigned Question's Choices

        foreach (var questionLink in activeQuestions)
        {
            var question = questionLink.Question;

            var questionName = $"Question {question.Id}";

            var allChoiceLinks = question.QuestionOptions.ToList();

            // Deleted choice links are invalid.

            var deletedChoiceLinks = allChoiceLinks
                .Where(qo => qo.IsDeleted)
                .ToList();

            AddCheck(
                $"{questionName} - Deleted Choices",
                deletedChoiceLinks.Count == 0,
                deletedChoiceLinks.Count == 0
                    ? "No deleted choice links were found."
                    : "This question contains deleted choice links."
            );

            // Only active choice links are considered.

            var activeChoiceLinks = allChoiceLinks
                .Where(qo => !qo.IsDeleted)
                .ToList();

            // Check if an active choice link points to a deleted
            // or missing Option.

            var invalidChoiceLinks = activeChoiceLinks
                .Where(qo =>
                    qo.Option == null ||
                    qo.Option.IsDeleted)
                .ToList();

            AddCheck(
                $"{questionName} - Choice Validity",
                invalidChoiceLinks.Count == 0,
                invalidChoiceLinks.Count == 0
                    ? "All linked choices are active."
                    : "One or more linked choices are missing or deleted."
            );

            // Valid active choices.

            var activeChoices = activeChoiceLinks
                .Where(qo =>
                    qo.Option != null &&
                    !qo.Option.IsDeleted)
                .ToList();

            // At least two active choices.

            AddCheck(
                $"{questionName} - Minimum Choices",
                activeChoices.Count >= 2,
                activeChoices.Count >= 2
                    ? "The question has at least two active choices."
                    : "The question must have at least two active choices."
            );

            // Distinct Option IDs.

            bool distinctOptionIds =
                activeChoices
                    .Select(qo => qo.OptionId)
                    .Distinct()
                    .Count() == activeChoices.Count;

            AddCheck(
                $"{questionName} - Unique Choice IDs",
                distinctOptionIds,
                distinctOptionIds
                    ? "All choice IDs are unique."
                    : "Duplicate choice IDs were found."
            );

            // Distinct choice texts (case-insensitive).

            bool distinctChoiceTexts =
                activeChoices
                    .All(qo => !string.IsNullOrWhiteSpace(qo.Option.Text))
                &&
                activeChoices
                    .Select(qo => qo.Option.Text.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == activeChoices.Count;

            AddCheck(
                $"{questionName} - Unique Choice Text",
                distinctChoiceTexts,
                distinctChoiceTexts
                    ? "All choice texts are non-empty and unique."
                    : "Choice texts must be non-empty and unique."
            );

            // Exactly one correct answer.

            int correctAnswersCount =
                activeChoices.Count(qo => qo.IsCorrect);

            AddCheck(
                $"{questionName} - Correct Answer",
                correctAnswersCount == 1,
                correctAnswersCount == 1
                    ? "The question has exactly one correct answer."
                    : "The question must have exactly one correct answer."
            );

            // Non-negative choice positions.

            bool choicePositionsAreValid =
                activeChoices.All(qo => qo.OrderIndex >= 0);

            AddCheck(
                $"{questionName} - Choice Positions",
                choicePositionsAreValid,
                choicePositionsAreValid
                    ? "All choice positions are non-negative."
                    : "Choice positions cannot be negative."
            );

            // Unique choice positions.

            bool choicePositionsAreUnique =
                activeChoices
                    .Select(qo => qo.OrderIndex)
                    .Distinct()
                    .Count() == activeChoices.Count;

            AddCheck(
                $"{questionName} - Duplicate Choice Positions",
                choicePositionsAreUnique,
                choicePositionsAreUnique
                    ? "All choice positions are unique."
                    : "Duplicate choice positions were found."
            );
        }

        // 9. Calculate Final Readiness

        result.IsReady = result.Checks.All(check => check.Passed);

        // Failed readiness still returns HTTP 200 with checklist.

        return RequestResponse<QuizReadinessDto>.OK(result, 200);
    }
}
