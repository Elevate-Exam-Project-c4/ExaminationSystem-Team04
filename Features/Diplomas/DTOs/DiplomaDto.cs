namespace exam_system.Features.Diplomas.DTOs;

public sealed class DiplomaDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public sealed class StudentQuizDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DurationMinutes { get; set; }
    public decimal PassScore { get; set; }
    public int? MaxAttempts { get; set; }
    public int TotalQuestionCount { get; set; }
    public bool IsEnrolled { get; set; }
    public decimal? BestFinalizedScore { get; set; }
    public int? RemainingAttempts { get; set; }
    public string Availability { get; set; } = string.Empty;
    public bool CanStart { get; set; }
    public bool CanResume { get; set; }
    public string? StartBlockedReason { get; set; }
    public int FinalizedAttempts { get; set; }
    public bool HasActiveAttempts { get; set; }
}

public sealed class StudentDiplomaDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<StudentQuizDto> Quizzes { get; set; } = new();
}
