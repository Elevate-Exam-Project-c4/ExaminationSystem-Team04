using exam_system.Features.Identity.ForgotPassword.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ForgotPassword.Validators
{

        public class ValidatePasswordResetTokenCommandValidator: AbstractValidator<ValidatePasswordResetTokenCommand>
        {
            public ValidatePasswordResetTokenCommandValidator()
            {
                RuleFor(x => x.Token)
                    .NotEmpty()
                    .WithMessage("Reset token is required.");
            }
        }
    
}
