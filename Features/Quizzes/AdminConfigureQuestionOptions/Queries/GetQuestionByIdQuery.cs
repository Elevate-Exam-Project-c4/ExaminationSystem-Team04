using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries
{
    public record GetQuestionByIdQuery(Guid questionId) : IRequest<RequestResponse<bool>>;
    
    
}
