using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Enums;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands
{
    public record FinalizeAttemptCommand(Guid attemptId , AttemptFinalizationSource source) : IRequest<RequestResponse<bool>>;
    
}
