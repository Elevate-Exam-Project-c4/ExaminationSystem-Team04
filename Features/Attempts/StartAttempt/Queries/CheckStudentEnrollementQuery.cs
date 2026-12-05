using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries
{
    public record CheckStudentEnrollementQuery(Guid studentId, Guid diplomaId) : IRequest<RequestResponse<bool>>;
    

    
}
