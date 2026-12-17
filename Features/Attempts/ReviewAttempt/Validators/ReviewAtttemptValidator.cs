using exam_system.Features.Attempts.ReviewAttempt.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.ReviewAttempt.Validators
{
    public class ReviewAtttemptValidator : AbstractValidator<ReviewAttemptQuery>
    {
        public ReviewAtttemptValidator()
        {
            RuleFor(x => x.attemptId).NotEmpty()
                .WithMessage("The attempt id Is required");


            RuleFor(x => x.studentId).NotEmpty()
                .WithMessage("The student id is required");
        }
    }
}
