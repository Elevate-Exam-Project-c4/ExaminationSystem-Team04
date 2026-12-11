using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Validators;

public class GetQuizReadinessValidator
    : AbstractValidator<GetQuizReadinessQuery>
{
    public GetQuizReadinessValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithMessage("Quiz Id is required.");
    }
}
