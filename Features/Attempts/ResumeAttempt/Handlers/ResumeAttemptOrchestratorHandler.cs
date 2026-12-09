using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers
{
    public class ResumeAttemptOrchestratorHandler : IRequestHandler<ResumeAttemptOrchestrator, RequestResponse<ResumeAttemptResultDTO>>
    {
        private readonly IMediator mediator;

        public ResumeAttemptOrchestratorHandler(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public async Task<RequestResponse<ResumeAttemptResultDTO>> Handle(ResumeAttemptOrchestrator request, CancellationToken cancellationToken)
        {
            var AttemptStatusResponse = await mediator.Send(new GetAttemptResumeStateQuery(request.attemptId, request.studentId));
          
            if(!AttemptStatusResponse.IsSuccess || AttemptStatusResponse.Data is null)
            {
                return RequestResponse<ResumeAttemptResultDTO>.Fail(AttemptStatusResponse.StatusCode, AttemptStatusResponse.Errors);


            }
            var statusDate = AttemptStatusResponse.Data;
            // already finalized get its data
            if(!statusDate.IsInProgress)
            {
                return await GetFinalizedAttemptOutCome(request.attemptId, cancellationToken);
            }
            // finalize it 
            if(DateTime.UtcNow >=statusDate.AttemptDeadline)
            {
                return await FinalizeAndGetOutCome(request.attemptId, cancellationToken);
            }

            // else do resume
            var resumeResponse = await mediator.Send(new ResumeAttemptQuery(request.attemptId, request.studentId));
            if (resumeResponse.Success && resumeResponse.Data is not null)
            {
                return RequestResponse<ResumeAttemptResultDTO>.OK(
                    new ResumeAttemptResultDTO
                    {
                        Outcome = Enum.ResumeAttemptOutCome.Active,
                        ActiveAttempt = resumeResponse.Data
                    },
                    200);
            }

            return RequestResponse<ResumeAttemptResultDTO>.Fail(
                resumeResponse.StatusCode,
                resumeResponse.Errors);

        }

        private async Task<RequestResponse<ResumeAttemptResultDTO>> FinalizeAndGetOutCome(Guid attemptId , CancellationToken ct)
        {
            // finalize
            var finalizResult = await mediator.Send(new FinalizeAttemptCommand(attemptId, AutomaticSubmissionAndRecovery.Enums.AttemptFinalizationSource.automatic));
            if(!finalizResult.Success)
            {
               return  RequestResponse<ResumeAttemptResultDTO>.Fail(finalizResult.StatusCode , finalizResult.Errors);   
            }

            return await GetFinalizedAttemptOutCome(attemptId, ct);
        }

        private async Task<RequestResponse<ResumeAttemptResultDTO>> GetFinalizedAttemptOutCome(Guid attemptId,  CancellationToken ct)
        {
            var outcomeResponse = await mediator.Send(
               new GetFinalizedAttemptOutcomeQuery(attemptId),
               ct);

            if (!outcomeResponse.Success)
            {
                return RequestResponse<ResumeAttemptResultDTO>.Fail(
                    outcomeResponse.StatusCode,
                    outcomeResponse.Errors);
            }

            return RequestResponse<ResumeAttemptResultDTO>.OK(
                new ResumeAttemptResultDTO
                {
                    Outcome = Enum.ResumeAttemptOutCome.Finalized,
                    FinalizedAttempt = outcomeResponse.Data
                },
               200);
        }
    }
}
