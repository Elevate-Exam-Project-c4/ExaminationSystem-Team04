using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Queries
{
    
    public record GetAttemptOwnerQuery(Guid attemptId) : IRequest<RequestResponse<Guid>>;
    
    
}
