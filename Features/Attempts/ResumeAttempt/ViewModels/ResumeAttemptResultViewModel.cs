using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Enum;

namespace exam_system.Features.Attempts.ResumeAttempt.ViewModels
{
    public class ResumeAttemptResultViewModel
    {
        public ResumeAttemptOutCome Outcome { get; set; }

        public ResumeAttemptViewModel? ActiveAttempt { get; set; }

        public FinalizedAttemptViewModel? FinalizedAttempt { get; set; }
    }
}
