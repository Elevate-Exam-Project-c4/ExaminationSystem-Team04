using exam_system.Common.Enums;
using exam_system.Common.User;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptHistory.Handlers;

public class GetAttemptQueryHandler :
    IRequestHandler<GetAttemptQuery, RequestResponse<PaginatedResult<GetAttemptDTO>>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;
    private readonly IUserContext userContext;

    public GetAttemptQueryHandler(IGenericRepository<QuizAttempt, Guid> genericRepository
        , IUserContext userContext)
    {
        this.genericRepository = genericRepository;
        this.userContext = userContext;
    }
    public async Task<RequestResponse<PaginatedResult<GetAttemptDTO>>> Handle(GetAttemptQuery request, CancellationToken cancellationToken)
    {
        var user = userContext.GetCurrentUser();
        if (user is null)
            return RequestResponse<PaginatedResult<GetAttemptDTO>>.Fail(401);
        var userId = user.Id;

        var now = DateTime.UtcNow;

        var allAttempts = genericRepository.GetAll().AsNoTracking();
        var baseQuery = allAttempts
            .AsNoTracking()
            .Where(x => x.StudentId == userId && !x.IsDeleted);

        var count = await baseQuery.CountAsync(cancellationToken);

        var offset = checked((int)(((long)request.pageIndex - 1) * request.pageSize));

        var items = await baseQuery
            .OrderByDescending(x => x.AttemptStartDate)
            .ThenByDescending(x => x.Id)
            .Skip(offset)
            .Take(request.pageSize)
            .Select(x => new GetAttemptDTO
            {
                AttemptId = x.Id,
                QuizId = x.QuizId,
                DiplomaId = x.Quiz.DiplomaId,
                TitelDiploma = x.Quiz.Diploma.Title,
                QuizTitleSnapShot = x.QuizTitleSnapShot,
                AttemptStartDate = x.AttemptStartDate,
                AttemptDeadline = x.AttemptDeadline,

                Status = x.Status,
                SubmittedAt = x.Status == QuizAttemptStatus.InProgress ? null : x.SubmittedAt,

                AttemptScore = (x.Status == QuizAttemptStatus.Submitted ||
                                x.Status == QuizAttemptStatus.TimeOut)
                    ? (decimal?)x.AttemptScore : null,

                IsPassed = (x.Status == QuizAttemptStatus.Submitted ||
                            x.Status == QuizAttemptStatus.TimeOut)
                    ? (bool?)x.IsPassed : null,

                BestScore = baseQuery
                    .Where(s => s.QuizId == x.QuizId &&
                        (s.Status == QuizAttemptStatus.Submitted ||
                         s.Status == QuizAttemptStatus.TimeOut))
                    .Max(s => (decimal?)s.AttemptScore),

                CanResume = x.Status == QuizAttemptStatus.InProgress && x.AttemptDeadline > now,
                CanReview = (x.Status == QuizAttemptStatus.Submitted || x.Status == QuizAttemptStatus.TimeOut)
                    && x.ReviewReleaseAt <= now
                    && !allAttempts.Any(a => a.QuizId == x.QuizId && !a.IsDeleted && a.Status == QuizAttemptStatus.InProgress),
                ReviewReleaseAt = x.ReviewReleaseAt
            })
            .ToListAsync(cancellationToken);

        var response = new PaginatedResult<GetAttemptDTO>
        {
            Items  = items,
            PageIndex = request.pageIndex,
            PageSize = request.pageSize,
            TotalCount = count,
        };



        return RequestResponse<PaginatedResult<GetAttemptDTO>>.OK( response,200);
    }
}
