using exam_system.Domain.Entities.Questions;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public record CreateQuestionCommand(string Text,string? Explaination) : IRequest<RequestResponse<Guid>>
    {
    }
}
