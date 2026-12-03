using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class UpdateOptionCommandValidator : AbstractValidator<UpdateOptionCommand>
    {
        public UpdateOptionCommandValidator()
        {
            RuleFor(x => x.newText).NotNull().NotEmpty().WithMessage("New Text Cannot be Empty nor null");
            RuleFor(x => x.id).NotEmpty().WithMessage("Option Id Cannot Be Empty");
        }
    }


}
