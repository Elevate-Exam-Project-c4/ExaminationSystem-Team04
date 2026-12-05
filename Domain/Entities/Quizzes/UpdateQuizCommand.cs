using exam_system.Common.Interfaces;
using exam_system.Features.Shared;
using exam_system.Features.Shared.QuizSettingsRequest;

using MediatR;

namespace exam_system.Domain.Entities.Quizzes
{
    public record UpdateQuizCommand : IRequest<QuizResult<QuizResponse>>, IQuizSettings
    {
        public Guid DiplomaId { get; }
        public Guid QuizId { get; }
        public string? Title { get; }
        public string? Instructions { get; }
        public DateTime? StartDate { get; }
        public DateTime? EndDate { get; }
        public int DurationMinutes { get; }
        public decimal PassScore { get; }
        public int? MaxAttempts { get; }
    }
}
