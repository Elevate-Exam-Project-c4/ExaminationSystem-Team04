using exam_system.Common.Interfaces;
using FluentValidation;

namespace exam_system.Features.Shared.QuizSettingsRequest;

public class QuizSettingsValidator<T> : AbstractValidator<T> where T : IQuizSettings
{
    public QuizSettingsValidator()
    {
        RuleFor(settings => settings.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Title is required.")
            .Must(title => title.Trim().Length is >= 3 and <= 200)
            .WithMessage("Title must be between 3 and 200 characters after trimming.");

        RuleFor(settings => settings.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required.");

        RuleFor(settings => settings.EndDate)
            .NotEmpty()
            .WithMessage("End date is required.")
            .GreaterThan(settings => settings.StartDate)
            .WithMessage("End date must be later than start date.");

        RuleFor(settings => settings.DurationMinutes)
            .GreaterThan(0)
            .WithMessage("Duration must be greater than zero.");

        RuleFor(settings => settings.PassScore)
            .InclusiveBetween(0m, 100m)
            .WithMessage("Pass score must be between 0 and 100.");

        RuleFor(settings => settings.MaxAttempts)
            .GreaterThan(0)
            .When(settings => settings.MaxAttempts.HasValue)
            .WithMessage("Maximum attempts must be greater than zero.");
    }
}
