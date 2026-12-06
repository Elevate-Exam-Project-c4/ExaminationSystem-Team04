using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class DeleteQuestionHandler : IRequestHandler<DeleteQuestionCommand, RequestResponse>
    {
        private readonly DeleteQuestionOrchestrator _orchestrator;
        public DeleteQuestionHandler(DeleteQuestionOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }
        public async Task<RequestResponse> Handle(DeleteQuestionCommand command, CancellationToken cancellationToken)
        {
            return await _orchestrator.DeleteQuestionAsync(command);
        }
    }
    
    
}