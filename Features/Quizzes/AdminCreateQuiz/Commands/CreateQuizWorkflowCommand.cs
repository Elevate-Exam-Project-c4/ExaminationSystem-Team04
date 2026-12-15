using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands;

public sealed record CreateQuizWorkflowCommand(CreateQuizCommand Command) : IRequest<RequestResponse<Guid>>;
