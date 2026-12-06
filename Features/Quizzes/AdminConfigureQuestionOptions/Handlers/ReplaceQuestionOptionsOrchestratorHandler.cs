using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using System.Data;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class ReplaceQuestionOptionsOrchestratorHandler : IRequestHandler<ReplaceQuestionOptionsOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator mediator;
        private readonly IUnitOfWork unitOfWork;

        public ReplaceQuestionOptionsOrchestratorHandler(IMediator mediator , IUnitOfWork unitOfWork)
        {
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(ReplaceQuestionOptionsOrchestrator request, CancellationToken cancellationToken)
        {

            var transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken); 
            try {
                // 1) check wheater question exists or not 
                var questionExistsResponse = await mediator.Send(new GetQuestionByIdQuery(request.questionId), cancellationToken);
                if (!questionExistsResponse.Success)
                {
                    return RequestResponse<bool>.Fail(questionExistsResponse.StatusCode, questionExistsResponse.Errors);

                }

                // 2) retrieve all active quizes that linked to that question
                var quizLinksReponse = await mediator.Send(new GetQuestionQuizLinkedQuery(request.questionId), cancellationToken);
                if (!quizLinksReponse.Success || quizLinksReponse.Data is null)
                {
                    return RequestResponse<bool>.Fail(quizLinksReponse.StatusCode, quizLinksReponse.Errors);
                }


                // 3) reject in case there exist at least on publish quiz
                if (quizLinksReponse.Data.Any(x => x.IsPublished))
                {
                    return RequestResponse<bool>.Fail(
                       409,
                       new Dictionary<string, string[]>
                       {
                        { "QuestionId", new[] { "This question is linked to a published quiz." } }
                       });
                }
                // 4) check whether linked quizes has attempts 
                var linkedQuizIds = quizLinksReponse.Data.Select(x => x.QuizId).Distinct().ToList();
                var isExistsAttemotsOnLinkedQuiz = await mediator.Send(new CheckQuizAttemptsQuery(linkedQuizIds));
                if (!isExistsAttemotsOnLinkedQuiz.Success)
                {
                    return RequestResponse<bool>.Fail(isExistsAttemotsOnLinkedQuiz.StatusCode, isExistsAttemotsOnLinkedQuiz.Errors);
                }
                if (isExistsAttemotsOnLinkedQuiz.Data) // has attempt
                {
                    return RequestResponse<bool>.Fail(
                        409,
                        new Dictionary<string, string[]>
                        {
                        { "QuestionId", new[] { "This question is linked to a quiz that has attempts." } }
                        });
                }


                // 5) validate selected optins

                var optionsValidationResponse = await mediator.Send(new ValidateSelectedOptionsQuery(request.options.Select(x => x.OptionId).ToList()));
                if (!optionsValidationResponse.Success)
                {
                    return RequestResponse<bool>.Fail(
                        optionsValidationResponse.StatusCode, optionsValidationResponse.Errors);
                }

                // 6) if all passes we call replsce question options command
                await transaction.CommitAsync();
                return await mediator.Send(new ReplaceQuestionOptionsCommand(request.questionId, request.options));
               

            } catch {
               await  transaction.RollbackAsync();

                throw;

            }
          


        }
    }
}
