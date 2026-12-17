using exam_system.Features.Identity.Logout.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.Logout.Validators
{
    public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(x => x.refreshToken)
                .NotEmpty()
                .WithMessage("Refresh token is required.");
        }
    }
}
