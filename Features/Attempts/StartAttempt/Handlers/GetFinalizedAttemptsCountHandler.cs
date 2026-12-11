using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class GetFinalizedAttemptsCountHandler : IRequestHandler<GetFinalizedAttemptsCount, RequestResponse<int>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public GetFinalizedAttemptsCountHandler(IGenericRepository<QuizAttempt , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<int>> Handle(GetFinalizedAttemptsCount request, CancellationToken cancellationToken)
        {
            var count = await genericRepository.GetAll()
                .CountAsync(x => x.StudentId == request.studentId && x.QuizId == request.quizId &&
                (x.Status == Common.Enums.QuizAttemptStatus.Submitted || x.Status == Common.Enums.QuizAttemptStatus.TimeOut)
                && !x.IsDeleted , cancellationToken
                );


            return RequestResponse<int>.OK(count, 200);

        }
    }
}
