using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class GetOptionsQueryValidator : AbstractValidator<GetOptionsQuery>
    {
        public GetOptionsQueryValidator()
        {
            RuleFor(x => x.pageIndex)
                .GreaterThanOrEqualTo(1).WithMessage("Page Index Must Be Greater Than 1");

            RuleFor(x => x.pageSize).
                GreaterThan(0).WithMessage("Page Size Must Be Greater Than 0");
            RuleFor(x => x.pageSize)
                .LessThanOrEqualTo(100)
                .WithMessage("Page size can be more than 100");
        }
    }
}
