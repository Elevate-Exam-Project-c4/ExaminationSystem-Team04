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
    }
}

    }
