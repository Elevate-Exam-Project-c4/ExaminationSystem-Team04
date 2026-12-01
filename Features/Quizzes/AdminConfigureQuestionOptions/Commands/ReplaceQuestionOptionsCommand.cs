using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands
{
    public record ReplaceQuestionOptionsCommand(Guid questionId , List<QuestionOptionConfigurationDTO> options) : IRequest<RequestResponse<bool>>;
    
    
}
