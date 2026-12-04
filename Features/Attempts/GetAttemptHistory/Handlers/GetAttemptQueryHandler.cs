using exam_system.Common.Enums;
using exam_system.Common.User;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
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
        var userId = userContext.GetCurrentUser()!.Id;

        var Basequery =  genericRepository.GetAll()
                       .Where(x => x.StudentId == userId);

        var count =await Basequery.CountAsync(cancellationToken);

        var query =await Basequery.

                      OrderByDescending(x => x.CreatedAt)
                     .Skip((request.pageIndex - 1) * request.pageSize)
                     .Take(request.pageSize)
                     .Select(x => new GetAttemptDTO
                     {

                         QuizId = x.QuizId,
                         DiplomaId = x.Quiz.DiplomaId,
                         TitelDiploma = x.Quiz.Diploma.Title,
                         TitelQuiz = x.Quiz.Title,
                         AttemptDeadline = x.AttemptDeadline,
                         AttemptStartDate = x.AttemptStartDate,


                         Status = x.Status == QuizAttemptStatus.InProgress &&
                         x.AttemptDeadline <= DateTime.Now
                         ? QuizAttemptStatus.TimeOut : x.Status

                         ,
                         SubmittedAt = x.SubmittedAt,


                         AttemptScore =
                         (x.IsPassed && x.Status != QuizAttemptStatus.InProgress)
                         ? x.AttemptScore : null,

                         IsPassed =
                         (x.IsPassed && x.Status != QuizAttemptStatus.InProgress)
                         ? x.IsPassed : null,


                         BestScore = genericRepository.GetAll()
                         .Where(s => s.StudentId == userId && s.QuizId == x.QuizId &&
                              s.Status != QuizAttemptStatus.InProgress
                            ).Max(x => x.AttemptScore),



                    CanResume = x.Status == QuizAttemptStatus.InProgress
                        && x.AttemptDeadline > DateTime.Now
                        && x.Quiz.EndDate > DateTime.Now
                     }

                     )

                       .ToListAsync(cancellationToken);

        var response = new PaginatedResult<GetAttemptDTO>
        {
            Items  = query,
            PageIndex = request.pageIndex,
            PageSize = request.pageSize,
            TotalCount = count,
        };



        return RequestResponse<PaginatedResult<GetAttemptDTO>>.OK( response,200);
    }
}
