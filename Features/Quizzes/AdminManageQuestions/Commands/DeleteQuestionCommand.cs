using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public record DeleteQuestionCommand(Guid Id) : IRequest<RequestResponse<Guid>>
    {
    }
}
