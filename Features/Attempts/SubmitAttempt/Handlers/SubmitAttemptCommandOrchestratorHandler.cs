using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public class SubmitAttemptCommandOrchestratorHandler : IRequestHandler<SubmitAttemptOrchestrator,RequestResponse<bool>>
    {
        private readonly IMediator mediator;

        public SubmitAttemptCommandOrchestratorHandler(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public async Task<RequestResponse<bool>> Handle(SubmitAttemptOrchestrator request, CancellationToken cancellationToken)
        {
            var ownerResponse = await mediator.Send(new GetAttemptOwnerQuery(request.attemptId));
            if(!ownerResponse.Success)
            {
                return RequestResponse<bool>.Fail(
                   ownerResponse.StatusCode,
                   ownerResponse.Errors);
            }
            // check owner ship
            if(ownerResponse.Data != request.studentId)
            {
                return RequestResponse<bool>.Fail(
                    403,
                    new Dictionary<string, string[]>
                    {
                        { "Attempt", new[] { "You are not authorized to submit this attempt." } }
                    });
            }
            // execute shared finalize
            var finalizedResponse = await mediator.Send(new FinalizeAttemptCommand(request.attemptId, AutomaticSubmissionAndRecovery.Enums.AttemptFinalizationSource.manual));

            if (!finalizedResponse.Success)
            {
                return RequestResponse<bool>.Fail(
                    finalizedResponse.StatusCode,
                    finalizedResponse.Errors);
            }
            return RequestResponse<bool>.OK(true, 200);

        }
    }
}
