using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries
{
    public record CheckQuizAttemptsQuery(List<Guid> quizIds) : IRequest<RequestResponse<bool>>;
    
    
}
