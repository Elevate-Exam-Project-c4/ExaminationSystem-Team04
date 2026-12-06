using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class CreateOptionCommandValidator : AbstractValidator<CreateOptionCommand>
    {
        public CreateOptionCommandValidator()
        {
            RuleFor(x => x.text).NotNull().NotEmpty().WithMessage("Option Text is required.");
        }
    }
}
