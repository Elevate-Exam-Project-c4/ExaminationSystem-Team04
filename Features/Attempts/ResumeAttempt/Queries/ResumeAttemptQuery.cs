using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Queries
{
    //Note: studentId is temporary until the identity is done
    public record ResumeAttemptQuery(Guid attemptId, Guid studentId) : IRequest<RequestResponse<ResumeAttemptDTO>>;
    
    
}
