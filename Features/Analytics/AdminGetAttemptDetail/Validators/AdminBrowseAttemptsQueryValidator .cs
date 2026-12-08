using exam_system.Features.Analytics.AdminGetAttemptDetail.Queries;
using FluentValidation;

namespace exam_system.Features.Analytics.AdminGetAttemptDetail.Validators;


public class AdminBrowseAttemptsQueryValidator : AbstractValidator<AdminBrowseAttemptsQuery>
{
    public AdminBrowseAttemptsQueryValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEqual(Guid.Empty)
            .When(x => x.QuizId.HasValue)
            .WithMessage("QuizId is invalid.");

        RuleFor(x => x.StudentId)
            .NotEqual(Guid.Empty)
            .When(x => x.StudentId.HasValue)
            .WithMessage("StudentId is invalid.");

        RuleFor(x => x.QuizAttemptStatus)
            .IsInEnum()
            .When(x => x.QuizAttemptStatus.HasValue)
            .WithMessage("Status must be in_progress, submitted, or timed_out.");

        RuleFor(x => x.SortDirection)
            .IsInEnum()
            .WithMessage("SortDirection must be ascending or descending.");

        RuleFor(x => x.PageIndex)
            .GreaterThanOrEqualTo(0)
            .WithMessage("PageIndex must be 0 or greater.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");
    }
}