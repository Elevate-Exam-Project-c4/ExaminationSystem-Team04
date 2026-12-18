using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.NavigateQuizQuestions.Commands;
using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Handlers;

public class NavigateAttemptCommandHandler(
    IGenericRepository<QuizAttempt, Guid> attempts,
    IUnitOfWork unitOfWork)
    : IRequestHandler<NavigateAttemptCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        NavigateAttemptCommand request,
        CancellationToken cancellationToken)
    {

        var attempt = await attempts.GetAll()
            .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
            return Fail(404, "attempt", "Attempt was not found.");

        if (attempt.StudentId != request.StudentId)
            return Fail(403, "attempt", "You are not authorized to navigate this attempt.");

        if (attempt.Status != QuizAttemptStatus.InProgress)
            return Fail(409, "attempt", "The attempt is not active.", ErrorCode.AttemptNotActive);

        if (DateTime.UtcNow >= attempt.AttemptDeadline)
            return DeadlineExpired();

        if (attempt.NavigationVersion != request.NavigationRevision)
            return Fail(409, "navigationRevision", "The navigation revision is outdated. Reload the current question.");

        var currentIndex = attempt.CurrentQuestionIndex;

        var order = await attempts.GetAll()
            .AsNoTracking()
            .Where(a => a.Id == request.AttemptId)
            .Select(a => new
            {
                Total = a.Questions.Count(),
                CurrentQuestionId = a.Questions
                    .Where(q => q.OrderIndex == currentIndex)
                    .Select(q => (Guid?)q.Id)
                    .FirstOrDefault()
            })
            .FirstAsync(cancellationToken);

        if (order.CurrentQuestionId is null)
            return Fail(404, "attempt", "The current question of the attempt was not found.", ErrorCode.CurrentQuestionNotFound);

        if (order.CurrentQuestionId != request.CurrentQuestionId)
            return Fail(409, "currentQuestionId", "This is not the current question of the attempt. Reload the current question.");

        long target = request.Direction switch
        {
            NavigationDirection.Next => (long)currentIndex + 1,
            NavigationDirection.Previous => (long)currentIndex - 1,
            NavigationDirection.GoTo => (long)(request.TargetQuestionNumber ?? 0) - 1,
            _ => -1
        };

        if (target < 0 || target >= order.Total)
            return Fail(400, "direction", "There is no question at the requested position.");

        if (target == currentIndex)
            return RequestResponse.OK();

     
        var now = DateTime.UtcNow;
        if (now >= attempt.AttemptDeadline)
            return DeadlineExpired();

        attempt.CurrentQuestionIndex = (int)target;
        attempt.NavigationVersion += 1;
        attempt.UpdatedAt = now;

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Fail(409, "attempt", "The attempt was modified concurrently. Reload the current question and retry.");
        }

        return RequestResponse.OK();
    }

    private static RequestResponse DeadlineExpired() =>
        Fail(409, "attempt", "The attempt deadline has passed.", ErrorCode.AttemptDeadlineExpired);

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
