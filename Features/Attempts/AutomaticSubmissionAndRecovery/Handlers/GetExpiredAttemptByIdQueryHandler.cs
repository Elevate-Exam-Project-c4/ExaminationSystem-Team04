using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public class GetExpiredAttemptByIdQueryHandler : IRequestHandler<GetExpiredAttemptByIdQuery, RequestResponse<List<Guid>>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public GetExpiredAttemptByIdQueryHandler(IGenericRepository<QuizAttempt , Guid> genericRepository )
        {
            this.genericRepository = genericRepository;
        }
        public async  Task<RequestResponse<List<Guid>>> Handle(GetExpiredAttemptByIdQuery request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var expiredAttemptsIds = await genericRepository.GetAll()
                .AsNoTracking().Where(x => x.Status == Common.Enums.QuizAttemptStatus.InProgress
                && now >= x.AttemptDeadline && !x.IsDeleted
                && (request.quizId == null || x.QuizId == request.quizId)
                ).Select(x => x.Id).ToListAsync(cancellationToken);

            return RequestResponse<List<Guid>>.OK(expiredAttemptsIds, 200);
        }
    }
}
