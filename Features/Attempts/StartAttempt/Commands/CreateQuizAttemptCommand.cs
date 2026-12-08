using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands
{
    public record CreateQuizAttemptCommand(Guid StudentId,
        Guid QuizId,
        DateTime AttemptStartDate,
        DateTime AttemptDeadline,
        decimal PassScoreSnapShot,
         DateTime ReviewReleaseAt,
        string QuizTitleSnapShot) : IRequest<RequestResponse<Guid>>;
    
    
}
