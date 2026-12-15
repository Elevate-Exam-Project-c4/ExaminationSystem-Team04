using exam_system.Features.Attempts.ReviewAttempt.Queries;
using FluentValidation;
using Org.BouncyCastle.Tls;

namespace exam_system.Features.Attempts.ReviewAttempt.Validators;

public class GetAttemptReviewQueryValidator : AbstractValidator<GetAttemptReviewQuery>

{

    public GetAttemptReviewQueryValidator()
    {
        RuleFor(x=>x.AttemptId).NotEmpty();
    }
}
