using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.ViewCuurentAttemptQuestion.Validators
{
    public class GetCurrentAttemptQuestionQueryValidator : AbstractValidator<GetCurrentAttemptQuestionQuery>
    {
        public GetCurrentAttemptQuestionQueryValidator()
        {
            RuleFor(x => x.attemptId).NotEmpty()
                .WithMessage("Attempt Id is Required.");
            // it will be removed since authentication is done.
            RuleFor(x => x.studentId).NotEmpty().
                WithMessage("Student Id is Required");


        }
    }
}
