using exam_system.Features.Diplomas.DTOs;
using FluentValidation;

namespace exam_system.Features.Diplomas.Validators;

public sealed class DiplomaDtoValidator : AbstractValidator<DiplomaRequestDto>
{
    public DiplomaDtoValidator()
    {
        RuleFor(x => x.Title).Cascade(CascadeMode.Stop)
            .NotEmpty().MinimumLength(3).MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}
