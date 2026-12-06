using exam_system.Common.Interfaces;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed record UpdateQuizCommand(
    Guid DiplomaId,
    Guid QuizId,
    string Title,
    string? Instructions,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts) : IRequest<RequestResponse>, IQuizSettings;
