using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers
{
    public class GetFinalizedAttemptOutComeQueryHandler : IRequestHandler<GetFinalizedAttemptOutcomeQuery, RequestResponse<FinalizedAttemptDTO>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public GetFinalizedAttemptOutComeQueryHandler(IGenericRepository<QuizAttempt,Guid> genericRepository ) 
        {




            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<FinalizedAttemptDTO>> Handle(GetFinalizedAttemptOutcomeQuery request, CancellationToken cancellationToken)
        {
            var attempt = await genericRepository.GetAll().AsNoTracking()
                .Where(x => !x.IsDeleted && x.Id == request.attemptId)
                .Select(x => new
                {
                    x.Id,
                    x.QuizId,
                    x.QuizTitleSnapShot,
                    x.AttemptScore,
                    x.IsPassed,
                    x.SubmittedAt,
                    x.Status

                }).FirstOrDefaultAsync();
            if(attempt==null)
            {
                var error = new Dictionary<string, string[]>
                {
                    { "Attempt" , new [] {"Attempt Not Exists"}}
                };
                return RequestResponse<FinalizedAttemptDTO>.Fail(404, error);
            }

            if(attempt.Status == Common.Enums.QuizAttemptStatus.InProgress)

            {
                var error = new Dictionary<string, string[]>
                {
                    { "Attempt" , new [] {"Cannot Get Finalized Result for in Progress Quiz Attempt"}}
                };
                return RequestResponse<FinalizedAttemptDTO>.Fail(404, error);
            }






            var result = new FinalizedAttemptDTO
            {
                AttemptId = attempt.Id,
                QuizId = attempt.QuizId,
                QuizTitle = attempt.QuizTitleSnapShot,
                AttemptScore = attempt.AttemptScore,
                IsPassed = attempt.IsPassed,
                SubmittedAt = attempt.SubmittedAt,
                Status = attempt.Status.ToString()
            };

            return RequestResponse<FinalizedAttemptDTO>.OK(result, 200);

        }
    }
}
