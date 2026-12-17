using exam_system.Features.Attempts.ReviewAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ReviewAttempt.Queries
{
    
    public record ReviewAttemptQuery(Guid attemptId , Guid studentId) : IRequest<RequestResponse<ReviewAttemptDTO>>;
    
    
}
