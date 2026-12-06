using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Orchestrators
{
    // student id is temporary until we implement the auth
    public record StartQuizAttemptOrchestrator(Guid quizId , Guid studentId) : IRequest<RequestResponse<Guid>>;
    
    
}
