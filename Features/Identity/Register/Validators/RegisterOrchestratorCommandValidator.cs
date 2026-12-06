using exam_system.Features.Identity.Register.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.Register.Validators
{
    public class RegisterOrchestratorCommandValidator : AbstractValidator<RegisterOrchestratorCommand>
    {
        public RegisterOrchestratorCommandValidator()
        {
            // Full Name
            RuleFor(x => x.FullName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Full name is required.")
                .Must(name => name.Trim().Length >= 2)
                .WithMessage("Full name must be at least 2 characters.")
                .Must(name => name.Trim().Length <= 100)
                .WithMessage("Full name must not exceed 100 characters.");
           
            // Email
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Invalid email address.")
                .MaximumLength(256)
                .WithMessage("Email must not exceed 256 characters.");

            // Password
            RuleFor(x => x.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Password is required.")
                .Custom((password, context) =>
                {
                    var errors = PasswordPolicy.Validate(password);

                    foreach (var error in errors)
                    {
                        context.AddFailure(error);
                    }
                });
        }
    }
}
