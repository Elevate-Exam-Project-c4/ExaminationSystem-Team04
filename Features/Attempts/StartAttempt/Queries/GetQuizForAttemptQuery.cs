using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public record GetQuizForAttemptQuery(Guid quizId) : IRequest<RequestResponse<QuizForAttemptDTO>>;
    
    
}
