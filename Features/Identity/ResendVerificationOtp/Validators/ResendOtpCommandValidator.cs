using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ResendVerificationOtp.Validators
{
    public class ResendOtpCommandValidator:AbstractValidator<ResendOtpCommand>
    {
        public ResendOtpCommandValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                    .WithMessage("Email is required.")
                .EmailAddress()
                    .WithMessage("Please enter a valid email address.")
                .MaximumLength(256)
                    .WithMessage("Email cannot exceed 256 characters.");
        }
    }
}
