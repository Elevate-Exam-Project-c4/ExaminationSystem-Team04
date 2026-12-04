using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.StartAttempt.Validators
{
    public class StartQuizAttemptValidator : AbstractValidator<StartQuizAttemptOrchestrator>
    {
        public StartQuizAttemptValidator()
        {
            RuleFor(x => x.quizId)
                .NotEmpty()
                .WithMessage("Quiz Id Is Required");
            //student id is temporary until we implement the auth
            RuleFor(x => x.studentId)
                .NotEmpty()
                .WithMessage("Student Id is Required");
                 
        }
    }
}
