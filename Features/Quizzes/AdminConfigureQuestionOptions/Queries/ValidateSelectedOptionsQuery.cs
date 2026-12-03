using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries
{
    public record ValidateSelectedOptionsQuery(List<Guid> optionIds) : IRequest<RequestResponse<bool>>;
    
    
}
