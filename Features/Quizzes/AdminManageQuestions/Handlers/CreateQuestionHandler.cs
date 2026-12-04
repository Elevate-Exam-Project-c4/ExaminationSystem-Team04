using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class CreateQuestionHandler : IRequestHandler<CreateQuestionCommand, RequestResponse<Guid>>
    {
        private readonly CreateQuestionOrchestrator _createQuestionOrchestrator;
        public CreateQuestionHandler(CreateQuestionOrchestrator createQuestionOrchestrator)
        {
            _createQuestionOrchestrator = createQuestionOrchestrator;
        }
        public async Task<RequestResponse<Guid>> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
        {
            return await _createQuestionOrchestrator.CreateQuestionAsync(request);
        }
    }
}
