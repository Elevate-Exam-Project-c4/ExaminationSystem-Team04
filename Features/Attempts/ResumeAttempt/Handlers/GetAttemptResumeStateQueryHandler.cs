using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers
{
    public class GetAttemptResumeStateQueryHandler : IRequestHandler<GetAttemptResumeStateQuery, RequestResponse<AttemptStateResumeDTO>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public GetAttemptResumeStateQueryHandler(IGenericRepository<QuizAttempt , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;




        }
        public async Task<RequestResponse<AttemptStateResumeDTO>> Handle(GetAttemptResumeStateQuery request, CancellationToken cancellationToken)
        {
            var attempt = await genericRepository.GetAll().
                AsNoTracking().Where(x => x.Id == request.attemptId && !x.IsDeleted)
                .Select(x => new
                {
                    x.StudentId,
                    x.Id,
                    IsInProgress = x.Status == Common.Enums.QuizAttemptStatus.InProgress,
                   x.AttemptDeadline,


                }).FirstOrDefaultAsync();



            if (attempt == null)
            {
                return RequestResponse<AttemptStateResumeDTO>.Fail(
                    404,
                    new Dictionary<string, string[]>
                    {
                        { "Attempt", new[] { "Attempt not found." } }
                    });
            }

            if (attempt.StudentId != request.studentId)
            {
                return RequestResponse<AttemptStateResumeDTO>.Fail(
                    403,
                    new Dictionary<string, string[]>
                    {
                        { "Ownership", new[] { "You are not allowed to access this attempt." } }
                    });
            }

            var data = new AttemptStateResumeDTO()
            {
                AttemptDeadline = attempt.AttemptDeadline,
                AttemptId = request.attemptId,
                IsInProgress = attempt.IsInProgress,
                StudentId = attempt.StudentId
            };

            return RequestResponse<AttemptStateResumeDTO>.OK(data, 200);

        }
    }
}
