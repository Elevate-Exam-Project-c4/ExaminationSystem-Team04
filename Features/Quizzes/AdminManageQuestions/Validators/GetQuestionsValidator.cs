using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Validators
{
    public class GetQuestionsValidator: AbstractValidator<GetQuestionsQuery>
    {
        public GetQuestionsValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0)
            .WithMessage("Page index must be greater than zero.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");
            //pagination overflow protection
            RuleFor(x => x)
               .Must(x =>
                   ((long)x.PageIndex - 1) * x.PageSize <= int.MaxValue)
               .When(x => x.PageIndex > 0 && x.PageSize >= 1 && x.PageSize <= 100)
               .WithMessage("Pagination offset exceeds the supported range.");
        }
    }

    }
