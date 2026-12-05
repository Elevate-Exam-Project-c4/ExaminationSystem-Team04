using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Features.Shared.QuizSettingsRequest
{
    public sealed record QuizResponse
    {
        public Guid Id { get; init; }
        public Guid DiplomaId { get; init; }
        public string Title { get; init; }
        public string? Instructions { get; init; }
        public DateTime StartDate { get; init; }
        public int DurationMinutes { get; init; }
        public DateTime EndDate { get; init; }
        public bool IsLocked { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }


        public QuizResponse(Quiz q, bool isLocked)
        {
            Id = q.Id;
            DiplomaId = q.DiplomaId;
            Title = q.Title;
            Instructions = q.Instructions;
            StartDate = q.StartDate;
            DurationMinutes = q.DurationMintues;
            EndDate = q.EndDate;
            IsLocked = isLocked;
            CreatedAt = q.CreatedAt;
            UpdatedAt = q.UpdatedAt;


        }
        public static QuizResponse FromQuiz(Quiz q, bool isLocked)
        {
            return new QuizResponse(q, isLocked);
        }
    }
}

