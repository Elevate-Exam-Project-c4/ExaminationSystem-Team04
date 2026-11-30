using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class GetOptionByIdQueryValidator : AbstractValidator<GetOptionByIdQuery>
    {
        public GetOptionByIdQueryValidator()
        {
            RuleFor(x => x.id).NotEmpty().WithMessage(" Option Id is Required")
                
;        }
    }
}
