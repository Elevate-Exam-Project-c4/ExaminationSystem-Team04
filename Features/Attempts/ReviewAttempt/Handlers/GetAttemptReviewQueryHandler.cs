using exam_system.Common.Enums;
using exam_system.Common.User;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Questions;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ReviewAttempt.DTOs;
using exam_system.Features.Attempts.ReviewAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ReviewAttempt.Handlers;

public class GetAttemptReviewQueryHandler
    : IRequestHandler<GetAttemptReviewQuery, RequestResponse<AttemptReviewDTO>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> repository;
    private readonly IUserContext userContext;

    public GetAttemptReviewQueryHandler
        (IGenericRepository<QuizAttempt , Guid> repository,
        IUserContext userContext)
    {
        this.repository = repository;
        this.userContext = userContext;
    }

    public async Task<RequestResponse<AttemptReviewDTO>> Handle(GetAttemptReviewQuery request, CancellationToken cancellationToken)
    {
        var user = userContext.GetCurrentUser();

        if (user is null)
        {

            return RequestResponse<AttemptReviewDTO>.Fail(
                    401,
                    new Dictionary<string, string[]>
                    {
                        ["User"] = ["Student not found"]

                    });
        }

        var BaseQuery = await repository.GetAll().AsNoTracking()
            .Where(x => x.Id == request.AttemptId &&
            !x.IsDeleted && x.Status == QuizAttemptStatus.InProgress &&
            x.StudentId == user.Id).
            Select(x => new
            {
                

                Questions =
                x.Questions.
                OrderBy(a => a.OrderIndex).
                Select(p => new ReviewQuestionDTO
                {
                    Position = p.OrderIndex,
                    IsAnswered = (p.Answer != null &&
                                 p.Answer.SelectedOptionId != null &&
                                 !p.Answer.IsDeleted)
                }).ToList(),




            }).FirstOrDefaultAsync(cancellationToken);



        if(BaseQuery == null)
        {

              return RequestResponse<AttemptReviewDTO>.Fail(
                    404,
                    new Dictionary<string, string[]>
                    {
                        ["Attempt"] =["Attempt not found."]
                     
                    });
        }


        int totalQueations = BaseQuery.Questions.Count();
       
        int Answered = BaseQuery.Questions.Count(p => p.IsAnswered);

        var UNAnswered = totalQueations - Answered;



        var dto = new AttemptReviewDTO
        {
            TotalQuestions = totalQueations,
            AnsweredCount = Answered,
            UnAsweredCount = UNAnswered,
            ReviewQuestion = BaseQuery.Questions.Where(x=>!x.IsAnswered).ToList(),


        };


      return  RequestResponse<AttemptReviewDTO>.OK(dto, 200);




    }
}
