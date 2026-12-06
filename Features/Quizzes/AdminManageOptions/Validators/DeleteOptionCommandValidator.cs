using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class DeleteOptionCommandValidator : AbstractValidator<DeleteOptionCommand>
    {
        public DeleteOptionCommandValidator()
        {
          RuleFor(x => x.id).NotEmpty().WithMessage("Option Id Is Required");
        }
    }
}
