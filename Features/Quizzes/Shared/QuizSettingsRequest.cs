using exam_system.Common.Interfaces;

namespace exam_system.Features.Quizzes.Shared;

public sealed record QuizSettingsRequest : IQuizSettings
{
    public string Title { get; init; } = string.Empty;
    public string? Instructions { get; init; }
    public DateTimeOffset StartDate { get; init; }
    public DateTimeOffset EndDate { get; init; }
    public int DurationMinutes { get; init; }
    public decimal PassScore { get; init; } = 60m;
    public int? MaxAttempts { get; init; }
}
