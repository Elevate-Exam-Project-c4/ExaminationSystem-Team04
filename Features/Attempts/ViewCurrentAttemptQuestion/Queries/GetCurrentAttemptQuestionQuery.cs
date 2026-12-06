using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ViewCuurentAttemptQuestion.Queries
{
    // Note: studentId will be removed once the authentication is done.
    public record GetCurrentAttemptQuestionQuery(Guid attemptId , Guid studentId) : IRequest<RequestResponse<CurrentAttemptQuestionDTO>>;
    
    
}
