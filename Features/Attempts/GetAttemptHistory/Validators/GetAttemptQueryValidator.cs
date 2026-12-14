using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.GetAttemptHistory.Validators;

public class GetAttemptQueryValidator : AbstractValidator<GetAttemptQuery>
{

    public GetAttemptQueryValidator()
    {
        RuleFor(x => x.pageIndex).GreaterThanOrEqualTo(1);

        RuleFor(x => x.pageSize).InclusiveBetween(1, 100);

        RuleFor(x => x)
            .Must(x => ((long)x.pageIndex - 1) * x.pageSize <= int.MaxValue)
            .When(x => x.pageIndex >= 1 && x.pageSize is >= 1 and <= 100)
            .WithMessage("Pagination offset is too large.");

    }
}
