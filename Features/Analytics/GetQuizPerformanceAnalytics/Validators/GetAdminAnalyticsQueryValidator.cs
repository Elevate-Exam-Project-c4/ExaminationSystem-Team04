using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using FluentValidation;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Validators
{
    public class GetAdminAnalyticsQueryValidator : AbstractValidator<GetAdminAnalyticsQuery>
    {
        public GetAdminAnalyticsQueryValidator()
        {
            RuleFor(x => x.StartDate)
                .NotEmpty().
                WithMessage("StartDate is required.");
          
            
            RuleFor(x => x.EndDate)
                .NotEmpty().
                WithMessage("EndDate is required.");

            RuleFor(x=>x)
                .Must(x=>x.StartDate <= x.EndDate)
                 .WithMessage("StartDate must be before or equal to EndDate.");
        }
    }
}
