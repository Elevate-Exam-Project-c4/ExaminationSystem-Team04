using exam_system.Features.Attempts.ResumeAttempt.Enum;

namespace exam_system.Features.Attempts.ResumeAttempt.DTOs
{
    public class ResumeAttemptResultDTO
    {
        public ResumeAttemptOutCome Outcome { get; set; }

        public ResumeAttemptDTO? ActiveAttempt { get; set; }

        public FinalizedAttemptDTO? FinalizedAttempt { get; set; }
    }
}
