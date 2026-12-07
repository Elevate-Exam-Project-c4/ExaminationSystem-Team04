using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public class GetAttemptOwnerQueryHandler : IRequestHandler<GetAttemptOwnerQuery, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public GetAttemptOwnerQueryHandler(IGenericRepository<QuizAttempt, Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<Guid>> Handle(GetAttemptOwnerQuery request, CancellationToken cancellationToken)
        {
            var stdId = await genericRepository.GetAll().AsNoTracking()
                .Where(x => x.Id == request.attemptId && !x.IsDeleted)
                .Select(x => x.StudentId)
                .FirstOrDefaultAsync();
            return RequestResponse<Guid>.OK(stdId, 200);

        }
    }
}
