using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.VerifyEmailOtp.Validators
{
    public class VerifyOtpCommandValidator
        : AbstractValidator<VerifyOtpCommand>
    {
        public VerifyOtpCommandValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.Otp)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Length(6)
                .Matches(@"^[0-9]{6}$")
                .WithMessage("OTP must contain exactly 6 digits.");
        }
    }
}
