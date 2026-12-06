using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;

public sealed record UnpublishQuizCommand(Guid DiplomaId, Guid QuizId) : IRequest<RequestResponse>;
