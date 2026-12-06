using exam_system.Common.Interfaces;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands;

public sealed record CreateQuizCommand(
    Guid DiplomaId,
    string Title,
    string? Instructions,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts) : IRequest<RequestResponse<Guid>>, IQuizSettings;


