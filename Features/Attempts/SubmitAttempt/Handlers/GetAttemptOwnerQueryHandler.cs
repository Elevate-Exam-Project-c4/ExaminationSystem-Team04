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
                .Select(x => (Guid?)x.StudentId)
                .FirstOrDefaultAsync();
            if (stdId is null)
            { return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]> { ["Attempt"] = ["Attempt not found."] }); }
            return RequestResponse<Guid>.OK(stdId.Value, 200);

        }
    }
}
