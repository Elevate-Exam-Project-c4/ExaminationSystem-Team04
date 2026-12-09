using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Analytics.AdminGetAttemptDetail.DTOs;
using exam_system.Features.Analytics.AdminGetAttemptDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminGetAttemptDetail.Handlers;

public class AdminBrowseAttemptsQueryHandler(IGenericRepository<QuizAttempt , Guid> repository) :
    IRequestHandler<AdminBrowseAttemptsQuery, RequestResponse<PaginatedResult<AdminAttemptListItemDto>>>
{

    
    public async Task<RequestResponse<PaginatedResult<AdminAttemptListItemDto>>> Handle(AdminBrowseAttemptsQuery request, CancellationToken cancellationToken)
    {
        var query = repository.GetAll().AsNoTracking().Where(x => !x.IsDeleted);

        if (request.QuizId.HasValue )
        {
            query = query.Where(x=>x.QuizId == request.QuizId);
        }

        if (request.StudentId.HasValue)
        {
            query = query.Where(x => x.StudentId == request.StudentId);
        }

        if (request.QuizAttemptStatus.HasValue)
        {
            query = query.Where(x => x.Status == request.QuizAttemptStatus.Value);
        }

        var Count = await query.CountAsync(cancellationToken: cancellationToken);

        var ordered = request.SortDirection == SortDirection.Ascending ?
                 query.OrderBy(x => x.SubmittedAt).ThenBy(x => x.Id) :
                 query.OrderByDescending(x => x.SubmittedAt).ThenBy(x => x.Id);

        var offset = checked((int)(((long)request.PageIndex - 1) * request.PageSize));


        var result =await ordered.Skip(offset).Take(request.PageSize)
            .Select(
            x => new AdminAttemptListItemDto(
                x.Id,
                x.QuizId,
                x.QuizTitleSnapShot,
                x.StudentId,

                x.Student.FullName,
                x.AttemptStartDate, x.SubmittedAt,
                x.Status == QuizAttemptStatus.InProgress ? null : x.AttemptScore,
                x.Status,

                x.Status == QuizAttemptStatus.InProgress ? null : x.IsPassed

                )
            ).ToArrayAsync(cancellationToken);


        var response = new PaginatedResult<AdminAttemptListItemDto>
        {
            Items = result,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            TotalCount = Count
        };

        return RequestResponse<PaginatedResult<AdminAttemptListItemDto>>.OK(response, 200); 
            
               
    }
}
