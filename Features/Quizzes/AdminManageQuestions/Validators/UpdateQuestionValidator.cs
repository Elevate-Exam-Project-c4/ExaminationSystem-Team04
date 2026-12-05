using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Validators
{
    public class UpdateQuestionValidator : AbstractValidator<UpdateQuestionCommand>
    {
        public UpdateQuestionValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Question ID is required.");

            RuleFor(x => x.Text)
                .NotEmpty()
                .Must(text => !string.IsNullOrWhiteSpace(text))
                .WithMessage("Question text is required.");
        }
    }
    
    
}
