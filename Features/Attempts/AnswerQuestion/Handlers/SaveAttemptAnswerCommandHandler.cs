
using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AnswerQuestion.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers;

public class SaveAttemptAnswerCommandHandler(
    IGenericRepository<QuizAttempt, Guid> attempts,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAttemptAnswerCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        SaveAttemptAnswerCommand request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        // 1. Load the attempt and its answers using one repository root.
        var attempt = await attempts.GetAll()
            .Include(a => a.Answers)
            .FirstOrDefaultAsync(
                a => a.Id == request.AttemptId && !a.IsDeleted,
                cancellationToken);

        if (attempt is null)
            return Fail(404, "attempt", "Attempt was not found.");

        // 2. Verify ownership.
        if (attempt.StudentId != request.StudentId)
        {
            return Fail(
                403,
                "attempt",
                "You are not authorized to answer this attempt.");
        }

        // 3. Verify attempt status.
        if (attempt.Status != QuizAttemptStatus.InProgress)
        {
            return Fail(
                409,
                "attempt",
                "The attempt is not active.",
                ErrorCode.AttemptNotActive);
        }

        // 4. Check the personal attempt deadline BEFORE mutations.
        if (now >= attempt.AttemptDeadline)
        {
            return Fail(
                409,
                "attempt",
                "The attempt deadline has passed.",
                ErrorCode.AttemptDeadlineExpired);
        }

        // 5. Validate navigation revision.
        if (attempt.NavigationVersion != request.NavigationRevision)
        {
            return Fail(
                409,
                "navigationRevision",
                "The navigation revision is outdated. Reload the current question.");
        }

        // 6. Validate that this is the current question.
        if (attempt.CurrentQuestionIndex != request.QuestionOrderIndex)
        {
            return Fail(
                409,
                "questionId",
                "This is not the current question of the attempt.");
        }

        // 7. Get the answer through the attempt navigation.
        var answer = attempt.Answers.FirstOrDefault(
            a => a.AttemptQuestionId == request.QuestionId);

        var currentRevision = answer?.AnswerRevision ?? 0;

        // 8. Same selection: successful no-op.
        if (answer is { IsDeleted: false } &&
            answer.SelectedOptionId == request.SelectedOptionId)
        {
            return RequestResponse.OK(204);
        }

        // 9. Reject stale answer revisions.
        if (request.AnswerRevision != currentRevision)
        {
            return Fail(
                409,
                "answerRevision",
                "The answer revision is outdated. Reload the current question.");
        }

        var isNewAnswer = false;

        // 10. Create or update the answer.
        if (answer is null)
        {
            answer = new AttemptAnswer
            {
                AttemptId = request.AttemptId,
                AttemptQuestionId = request.QuestionId,
                SelectedOptionId = request.SelectedOptionId,
                AnswerRevision = 1,
                AnsweredAt = now,
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            };

            // Add through the QuizAttempt aggregate navigation.
            attempt.Answers.Add(answer);

            isNewAnswer = true;
        }
        else
        {
            answer.SelectedOptionId = request.SelectedOptionId;
            answer.AnswerRevision = currentRevision + 1;
            answer.AnsweredAt = now;
            answer.UpdatedAt = now;

            // Reactivate an existing soft-deleted answer.
            answer.IsDeleted = false;
            answer.DeletedAt = null;
        }

        attempt.UpdatedAt = now;

        try
        {
            // 11. Final deadline check immediately before persistence.
            if (DateTime.UtcNow >= attempt.AttemptDeadline)
            {
                // Remove a newly added answer from the navigation.
                if (isNewAnswer)
                {
                    unitOfWork.DiscardTrackedChanges(answer);
                    attempt.Answers.Remove(answer);
                }
                else
                {
                    unitOfWork.DiscardTrackedChanges(answer);
                }

                unitOfWork.DiscardTrackedChanges(attempt);

                return Fail(
                    409,
                    "attempt",
                    "The attempt deadline has passed.",
                    ErrorCode.AttemptDeadlineExpired);
            }

            // 12. Persist the answer and attempt update together.
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Fail(
                409,
                "attempt",
                "The attempt was modified concurrently. Reload and retry.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            {
                Number: 2601 or 2627
            })
        {
            return Fail(
                409,
                "attempt",
                "The answer was saved concurrently. Reload and retry.");
        }

        return RequestResponse.OK(204);
    }

    private static RequestResponse Fail(
        int statusCode,
        string field,
        string message,
        ErrorCode errorCode = ErrorCode.None) =>
        new()
        {
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Errors = new Dictionary<string, string[]>
            {
                [field] = [message]
            }
        };
}
