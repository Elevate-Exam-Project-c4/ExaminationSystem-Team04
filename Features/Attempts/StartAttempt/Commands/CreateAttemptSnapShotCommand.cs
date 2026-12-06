using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands
{
    public record CreateAttemptSnapShotCommand(Guid AttemptId,
        List<QuestionForAttemptDTO> Questions) : IRequest<RequestResponse<bool>>;
    
    
}
