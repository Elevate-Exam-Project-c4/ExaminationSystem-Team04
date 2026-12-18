using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;

public sealed record QuizSettingsDto(
    Guid Id,
    Guid DiplomaId,
    string Title,
    string? Instructions,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts,
    QuizStatus Status,
    bool IsLocked,
    DateTime CreatedAt,
    DateTime UpdatedAt);
