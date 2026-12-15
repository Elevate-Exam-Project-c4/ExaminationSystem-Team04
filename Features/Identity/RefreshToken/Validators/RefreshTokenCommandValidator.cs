using exam_system.Features.Identity.RefreshToken.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.RefreshToken.Validators
{
    public class RefreshTokenCommandValidator:AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .WithMessage("Refresh token is required.");
        }
    }
}
