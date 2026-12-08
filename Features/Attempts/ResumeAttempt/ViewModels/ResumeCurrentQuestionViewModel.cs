using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;

namespace exam_system.Features.Attempts.ResumeAttempt.ViewModels
{
    public class ResumeCurrentQuestionViewModel
    {
        public Guid AttemptQuestionId { get; set; }
        public Guid? OriginalQuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public Guid? SavedSelectedOptionId { get; set; }
        public List<ResumeOptionDTO> Options { get; set; } = [];
    }
}
