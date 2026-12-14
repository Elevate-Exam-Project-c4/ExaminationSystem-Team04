using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.ResumeAttempt.Validators
{
    public class ResumeAttemptOrchestratorValidator : AbstractValidator<ResumeAttemptOrchestrator>
    {
        public ResumeAttemptOrchestratorValidator()
        {
            RuleFor(x => x.attemptId)
                .NotEmpty()
                .WithMessage("The Attempt Id is Required");
            // Note stdId is temporary until the identity is completed.

            RuleFor(x => x.studentId)
                .NotEmpty()
                .WithMessage("The student Id is required");
        }
    }
}
