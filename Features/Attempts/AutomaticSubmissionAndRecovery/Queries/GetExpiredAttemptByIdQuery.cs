using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries
{
    public record GetExpiredAttemptByIdQuery(Guid? quizId = null) : IRequest<RequestResponse<List<Guid>>>;
   
}
