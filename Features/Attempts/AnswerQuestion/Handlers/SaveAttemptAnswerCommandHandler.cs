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
    IGenericRepository<AttemptAnswer, int> answers,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAttemptAnswerCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        SaveAttemptAnswerCommand request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;


        var attempt = await attempts.GetAll()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
            return Fail(404, "attempt", "Attempt was not found.");

        if (attempt.StudentId != request.StudentId)
            return Fail(403, "attempt", "You are not authorized to answer this attempt.");

        if (attempt.Status != QuizAttemptStatus.InProgress)
            return Fail(409, "attempt", "The attempt is not active.", ErrorCode.AttemptNotActive);

        if (now >= attempt.AttemptDeadline)
            return Fail(409, "attempt", "The attempt deadline has passed.", ErrorCode.AttemptDeadlineExpired);

        if (attempt.NavigationVersion != request.NavigationRevision)
            return Fail(409, "navigationRevision", "The navigation revision is outdated. Reload the current question.");

        if (attempt.CurrentQuestionIndex != request.QuestionOrderIndex)
            return Fail(409, "questionId", "This is not the current question of the attempt.");

        var answer = await answers.GetAll()
            .FirstOrDefaultAsync(
                a => a.AttemptId == request.AttemptId && a.AttemptQuestionId == request.QuestionId,
                cancellationToken);

        var currentRevision = answer?.AnswerRevision ?? 0;


        if (answer is { IsDeleted: false } &&
            answer.SelectedOptionId == request.SelectedOptionId)
        {
            return RequestResponse.OK(204);
        }

        if (request.AnswerRevision != currentRevision)
            return Fail(409, "answerRevision", "The answer revision is outdated. Reload the current question.");

        if (answer is null)
        {
            await answers.AddAsync(new AttemptAnswer
            {
                AttemptId = request.AttemptId,
                AttemptQuestionId = request.QuestionId,
                SelectedOptionId = request.SelectedOptionId,
                AnswerRevision = 1,
                AnsweredAt = now,
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            }, cancellationToken);
        }
        else
        {
            answer.SelectedOptionId = request.SelectedOptionId;
            answer.AnswerRevision = currentRevision + 1;
            answer.AnsweredAt = now;
            answer.UpdatedAt = now;
            answer.IsDeleted = false;
            answer.DeletedAt = null;
        }


        attempt.UpdatedAt = now;

        try
        {
            if (DateTime.UtcNow >= attempt.AttemptDeadline)
            {
                return Fail(
                    409,
                    "attempt",
                    "The attempt deadline has passed.",
                    ErrorCode.AttemptDeadlineExpired);
            }
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Fail(409, "attempt", "The attempt was modified concurrently. Reload and retry.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Fail(409, "attempt", "The answer was saved concurrently. Reload and retry.");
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
            Errors = new Dictionary<string, string[]> { [field] = [message] }
        };
}

