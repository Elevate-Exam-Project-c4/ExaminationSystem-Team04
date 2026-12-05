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

            RuleFor(x => x.EndDate)
       .Must(x => x.Date < DateTime.MaxValue.Date)
       .WithMessage("End date is outside the supported range.");

            RuleFor(x => x)
                .Must(x => x.StartDate.Date <= x.EndDate.Date)   
                .WithMessage("StartDate must be before or equal to EndDate.");
        }
    }
}
