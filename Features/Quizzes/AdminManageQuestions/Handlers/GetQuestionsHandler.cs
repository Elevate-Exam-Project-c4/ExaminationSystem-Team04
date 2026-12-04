using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class GetQuestionsHandler
        : IRequestHandler<GetQuestionsQuery,
            RequestResponse<PaginatedResult<QuestionListDto>>>
    {
        private readonly GetQuestionsOrchestrator _orchestrator;

        public GetQuestionsHandler(GetQuestionsOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<RequestResponse<PaginatedResult<QuestionListDto>>> Handle(
            GetQuestionsQuery request,
            CancellationToken cancellationToken)
        {
            return await _orchestrator.GetQuestionsAsync(request, cancellationToken);
        }
    }
}

