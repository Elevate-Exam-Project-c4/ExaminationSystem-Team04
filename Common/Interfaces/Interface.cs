namespace exam_system.Common.Interfaces
{
    public interface IQuizSettings
    {
        string? Title { get; }
        string? Instructions { get; }
        DateTime? StartDate { get; }
        DateTime? EndDate { get; }
        int DurationMinutes { get; }
        decimal PassScore { get; }
        int? MaxAttempts { get; }

    }
}
