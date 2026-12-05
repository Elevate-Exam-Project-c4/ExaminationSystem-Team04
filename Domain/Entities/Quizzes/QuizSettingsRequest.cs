namespace exam_system.Domain.Entities.Quizzes
{
    public record QuizSettingsRequest
    {
        public string? Title { get; init; }
        public string? Instructions { get; init; }
        public DateTime? StartDate { get; init; }

        public DateTime? EndDate { get; init; }

        public int DurationMinutes { get; init; }

        public decimal PassScore { get; init; } = 60;

        public int? MaxAttempts { get; init; } = null;
    }
}
