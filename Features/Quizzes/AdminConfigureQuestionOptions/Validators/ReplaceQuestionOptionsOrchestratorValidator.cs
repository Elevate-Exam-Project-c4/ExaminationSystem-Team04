using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Validators
{
    public class ReplaceQuestionOptionsOrchestratorValidator : AbstractValidator<ReplaceQuestionOptionsOrchestrator>
    {
        public ReplaceQuestionOptionsOrchestratorValidator()
        {
            // QuestionId must exist
            RuleFor(x => x.questionId).NotEmpty().WithMessage("Question Id is Required");

            //Question must have at least 2 choices
            RuleFor(x => x.options).NotNull()
                .WithMessage("Options are Required")
                .Must(x => x!= null && x.Count() >= 2)
                .WithMessage("At Least 2 Options Are Required");

            // each choice must refer to valid option id 

            RuleForEach(x => x.options)
                .ChildRules(choice =>
                {
                    choice.RuleFor(y => y.OptionId).NotEmpty()
                     .WithMessage("Option Id is Required");

                });

            // the same option id cannot appear more than 1
            RuleFor(x => x.options).
                Must(options => options == null || options.Select(option => option.OptionId).Distinct().Count() == options.Count())
                .WithMessage("Duplicate Option Ids Doesnot Allowed");

            //only one choice can marked as correct
            RuleFor(x => x.options)
                .Must(ops => ops == null || ops.Count(op => op.IsCorrect) == 1)
                .WithMessage("Exactly one Correct Choice is Required");

            //order index must be unique and consecutive
            RuleFor(x => x.options).
                Must(options => options == null || options.Select(option => option.OrderIndex).Distinct().Count()
                == options.Count()
                && options.OrderBy(x => x.OrderIndex).Select((x, index) => x.OrderIndex == index + 1).All(valid => valid))
                .WithMessage("Order indexes must be unique and consecutive, starting from 1.");
               
        }
    }
}
