using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class GetQuestionOptionsOrchestratorHandler : IRequestHandler<GetQuestionOptionsOrchestrator, RequestResponse<QuestionOptionsDTO>>
    {
        private readonly IMediator mediator;

        public GetQuestionOptionsOrchestratorHandler(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public async  Task<RequestResponse<QuestionOptionsDTO>> Handle(GetQuestionOptionsOrchestrator request, CancellationToken cancellationToken)
        {
            var response = await mediator.Send(new GetQuestionByIdQuery(request.questionId));
            if(!response.Success)
            {
                return RequestResponse<QuestionOptionsDTO>.Fail(response.StatusCode, response.Errors);
            }
            var questionOptionsResponse  = await mediator.Send(new GetQuestionOptionsQuery(request.questionId));
            if(!questionOptionsResponse.Success || questionOptionsResponse.Data is null)
            {
                return RequestResponse<QuestionOptionsDTO>.Fail(questionOptionsResponse.StatusCode, questionOptionsResponse.Errors);
            }

            return RequestResponse<QuestionOptionsDTO>.OK(questionOptionsResponse.Data, questionOptionsResponse.StatusCode);

        }
    }
}
