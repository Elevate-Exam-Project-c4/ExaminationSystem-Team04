using exam_system.Features.Shared;
using exam_system.Features.Shared.QuizSettingsRequest;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands
{
    public record CreateQuizCommand : IRequest<QuizResult<QuizResponse>>, IQuizSettings
    {
        public CreateQuizCommand(Guid diplomaId, string? title, string? instructions, DateTime? startDate, DateTime? endDate, int durationMinutes, decimal passScore, int? maxAttempts)
        {
            DiplomaId = diplomaId;
            Title = title;
            Instructions = instructions;
            StartDate = startDate;
            EndDate = endDate;
            DurationMinutes = durationMinutes;
            PassScore = passScore;
            MaxAttempts = maxAttempts;
        }

        public Guid DiplomaId { get; init; }
        public string? Title { get; init; }
        public string? Instructions { get; init; }
        public DateTime? StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public int DurationMinutes { get; init; }
        public decimal PassScore { get; init; }
        public int? MaxAttempts { get; init; }
    }
}
 

