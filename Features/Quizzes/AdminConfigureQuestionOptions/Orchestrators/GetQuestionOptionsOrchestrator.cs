using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators
{
    public record GetQuestionOptionsOrchestrator(Guid questionId) : IRequest<RequestResponse<QuestionOptionsDTO>>;
    
}
