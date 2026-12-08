using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Queries
{
    public record GetAttemptResumeStateQuery(Guid attemptId , Guid studentId) : IRequest<RequestResponse<AttemptStateResumeDTO>>;
    

    
}
