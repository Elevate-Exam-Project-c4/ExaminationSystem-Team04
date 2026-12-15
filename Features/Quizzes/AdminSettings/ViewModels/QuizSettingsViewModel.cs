using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.AdminSettings.ViewModels;

public sealed class QuizSettingsViewModel
{
    public Guid Id { get; set; }
    public Guid DiplomaId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DurationMinutes { get; set; }
    public decimal PassScore { get; set; }
    public int? MaxAttempts { get; set; }
    public QuizStatus Status { get; set; }
    public bool IsLocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
