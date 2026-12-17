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

        var attempt = await repository.GetAll().AsNoTracking()
        .Where(x => x.Id == request.AttemptId && !x.IsDeleted)
        .Select(x => new
        {
            x.StudentId,
            x.Status,
            x.AttemptDeadline,
            Questions = x.Questions
                .OrderBy(q => q.OrderIndex)
                .Select(q => new ReviewQuestionDTO
                {
                    Position = q.OrderIndex,
                    IsAnswered = q.Answer != null
                              && q.Answer.SelectedOptionId != null
                              && !q.Answer.IsDeleted
                })
                .ToList()
        })
        .FirstOrDefaultAsync(cancellationToken);

        
        if (attempt is null)
        {
            return RequestResponse<AttemptReviewDTO>.Fail(
                404,
                new Dictionary<string, string[]>
                {
                    ["Attempt"] = ["Attempt not found."]
                });
        }

        
        if (attempt.StudentId != user.Id)
        {
            return RequestResponse<AttemptReviewDTO>.Fail(
                403,
                new Dictionary<string, string[]>
                {
                    ["Attempt"] = ["You do not own this attempt."]
                });
        }

        
        if (attempt.Status != QuizAttemptStatus.InProgress
            || attempt.AttemptDeadline <= DateTime.UtcNow)
        {
            return RequestResponse<AttemptReviewDTO>.Fail(
                409,
                new Dictionary<string, string[]>
                {
                    ["Attempt"] = ["The attempt is no longer active."]
                });
        }

        var total = attempt.Questions.Count;
        var answered = attempt.Questions.Count(q => q.IsAnswered);

        var dto = new AttemptReviewDTO
        {
            TotalQuestions = total,
            AnsweredCount = answered,
            UnAsweredCount = total - answered,
            ReviewQuestion = attempt.Questions   
        };

        return RequestResponse<AttemptReviewDTO>.OK(dto, 200);




    }
}
