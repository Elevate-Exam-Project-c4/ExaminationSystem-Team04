using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Validators
{
    public class GetQuestionByIdValidator : AbstractValidator<GetQuestionByIdQuery>
    {
        public GetQuestionByIdValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Question Id is required.");
        }
    }
}
