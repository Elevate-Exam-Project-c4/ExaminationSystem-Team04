using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;

public sealed record DetachQuizQuestionsCommand(Guid DiplomaId, Guid QuizId) : IRequest<RequestResponse>;
