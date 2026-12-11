using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Commands;

public sealed record PublishQuizWorkflowCommand(Guid DiplomaId, Guid QuizId) : IRequest<RequestResponse>;
