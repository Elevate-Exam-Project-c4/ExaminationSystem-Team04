using exam_system.Common.Enums;
using exam_system.Common.User;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.GetAttemptResults.DTOs;
using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptResults.Handlers;

public class GetAttemptResultsQueryHandler :
    IRequestHandler<GetAttemptResultsQuery, RequestResponse<AttemptResultDTO>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> repository;
    private readonly IUserContext userContext;

    public GetAttemptResultsQueryHandler(
        IGenericRepository<QuizAttempt, Guid> repository, IUserContext userContext)
    {
        this.repository = repository;
        this.userContext = userContext;
    }

    public async Task<RequestResponse<AttemptResultDTO>> Handle(GetAttemptResultsQuery request, CancellationToken cancellationToken)
    {
        var user = userContext.GetCurrentUser();

       

        var now = DateTime.UtcNow;

        

        if (user is null )
        {
                    return RequestResponse<AttemptResultDTO>.Fail(401,
               new Dictionary<string, string[]>
               {
                   ["Unauthorized"] = ["You do not own this attempt."]
               });
        }

        var attempt  =await repository.GetAll().AsNoTracking()
            .Where(x=>x.Id == request.AttemptId && !x.IsDeleted).
                                          FirstOrDefaultAsync(cancellationToken);
        



        if (attempt == null) 
        {
            return RequestResponse<AttemptResultDTO>.Fail
                (404, new Dictionary<string, string[]>
            {
                ["AttemptResult"] = ["Not Found"]
            });

        }
        if (attempt.StudentId != user.Id) 
        {
            return RequestResponse<AttemptResultDTO>.Fail
                (403, new Dictionary<string, string[]>
            {
                ["Student"] = ["something Error"]
            });

        }



        if (attempt.Status == QuizAttemptStatus.InProgress)
        {
           return RequestResponse<AttemptResultDTO>.Fail(409,
           new Dictionary<string, string[]>
           {
               ["Attempt"] = ["The attempt is not finalized yet."]
           });

        }


        //First : check about all students are submitted
        var HasInProgress =await repository.GetAll().AsNoTracking().
            AnyAsync(
            x=>x.QuizId == attempt.QuizId &&
            x.Status == QuizAttemptStatus.InProgress && !x.IsDeleted,
            cancellationToken);

        var ScoreAttempt = attempt.AttemptScore;
        var BestScoreAttempt = await repository.GetAll()
                                               .Where(q=>q.QuizId == attempt.QuizId
                                                && q.StudentId == user.Id
                                                && (q.Status == QuizAttemptStatus.Submitted ||
                                                 q.Status == QuizAttemptStatus.TimeOut)
                                                 && !q.IsDeleted)
                                               .MaxAsync(q=>(decimal?)q.AttemptScore, cancellationToken);

        var IsSuccessAttempt = attempt.IsPassed;

        var ReviewReleaseAtAttempt = attempt.ReviewReleaseAt;



        var result = new AttemptResultDTO
        {
            Score = ScoreAttempt,
            BestScore = BestScoreAttempt,
            IsSuccess = IsSuccessAttempt,
            ReviewReleaseAt = ReviewReleaseAtAttempt
        };

        var canReview  = now >= ReviewReleaseAtAttempt  && !HasInProgress; 
                          

        if (!canReview)    
        {
            result.resultQuestions = [];
        }
        else
        {


            result.resultQuestions = await
                                repository.GetAll().AsNoTracking()
                                .Where(x => x.Id == request.AttemptId
                                         && !x.IsDeleted)
                                .SelectMany(x => x.Questions)
                                .OrderBy(x => x.OrderIndex)
                                .Select(q => new ResultQuestionDTO
                                {
                                    QuestionText = q.QuestionText,
                                    Explanation = q.Explanation,
                                    IsCorrect = q.Answer != null &&
                                                !q.Answer.IsDeleted &&
                                                 q.Options.Any(x => x.IsCorrect && x.Id == q.Answer.SelectedOptionId),
                                    resultOptions =
                                                  q.Options.
                                                  OrderBy(x => x.OptionOrder).
                                               Select(op => new ResultOptionDTO
                                               {
                                                   IsCorrect = op.IsCorrect,
                                                   OptionText = op.OptionText,
                                                   IsSelected = q.Answer != null &&
                                                               !q.Answer.IsDeleted &&
                                                               q.Answer.SelectedOptionId == op.Id
                                               }).ToList()

                                }).ToListAsync(cancellationToken);
                                            
           
        }

        return RequestResponse<AttemptResultDTO>.OK(result, 200);


    }
}
