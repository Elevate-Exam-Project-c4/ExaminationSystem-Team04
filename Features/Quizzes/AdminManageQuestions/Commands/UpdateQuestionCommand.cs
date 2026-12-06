using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public record  UpdateQuestionCommand(Guid Id, string Text, string? Explaination) : IRequest<RequestResponse<Guid>>
    {
    }
}
