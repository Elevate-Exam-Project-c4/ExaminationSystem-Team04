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
                GreaterThan(0).
                InclusiveBetween(0,50).   // as user can enter 1000000
                WithMessage("Page Size Must Be Greater Than 0");
        }
    }
}
