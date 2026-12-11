using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public record GetFinalizedAttemptsCount(Guid studentId, Guid quizId) : IRequest<RequestResponse<int>>;
    
    
}
