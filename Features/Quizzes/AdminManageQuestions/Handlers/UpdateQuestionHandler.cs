using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class UpdateQuestionHandler : IRequestHandler<UpdateQuestionCommand, RequestResponse<Guid>>
    {
        private readonly UpdateQuestionOrchestrator _orchestrator;

        public UpdateQuestionHandler(
            UpdateQuestionOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<RequestResponse<Guid>> Handle(
            UpdateQuestionCommand request,
            CancellationToken cancellationToken)
        {
            return await _orchestrator.UpdateQuestionAsync(request);
        }
    }
    
    }

