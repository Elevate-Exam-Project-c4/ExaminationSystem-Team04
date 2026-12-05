using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class GetQuestionByIdHandler:IRequestHandler<GetQuestionByIdQuery, RequestResponse<QuestionDetailsDto>>
    {
        private readonly GetQuestionByIdOrchestrator _orchestrator;
        public GetQuestionByIdHandler(GetQuestionByIdOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }
        public async Task<RequestResponse<QuestionDetailsDto>> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
        {
            return await _orchestrator.GetQuestionByIdAsync(request, cancellationToken);
        }
    }
}
