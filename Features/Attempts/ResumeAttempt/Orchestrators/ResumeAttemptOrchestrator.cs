using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Orchestrators
{
    // Note stdId is temporary until the identity is completed.
    public record ResumeAttemptOrchestrator( Guid attemptId , Guid studentId) : IRequest<RequestResponse<ResumeAttemptResultDTO>>;
    
    
}
