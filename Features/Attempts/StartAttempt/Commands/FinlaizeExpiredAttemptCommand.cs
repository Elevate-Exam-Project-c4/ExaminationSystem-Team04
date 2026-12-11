using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands
{
    public record FinlaizeExpiredAttemptCommand(Guid attemptId) : IRequest<RequestResponse<bool>>;
    
    
}
