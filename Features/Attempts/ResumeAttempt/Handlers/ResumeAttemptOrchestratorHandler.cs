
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
                var errors = new Dictionary<string, string[]>
        {
            { "Status", new[] { "This attempt is no longer active." } }
        };

                return RequestResponse<ResumeAttemptResultDTO>.Fail(409, errors);
            }
            // finalize it 
            if(DateTime.UtcNow >=statusDate.AttemptDeadline)
            {

                var errors = new Dictionary<string, string[]>
        {
            { "Deadline", new[] { "This attempt has expired and cannot be resumed." } }
        };

                return RequestResponse<ResumeAttemptResultDTO>.Fail(409, errors);
            }

            // else do resume
            var resumeResponse = await mediator.Send(new ResumeAttemptQuery(request.attemptId, request.studentId));
            if (!resumeResponse.Success || resumeResponse.Data is null)
            {
                return RequestResponse<ResumeAttemptResultDTO>.Fail(
                    resumeResponse.StatusCode,
                    resumeResponse.Errors);
            }

            return RequestResponse<ResumeAttemptResultDTO>.OK(
                new ResumeAttemptResultDTO
                {
                    Outcome = Enum.ResumeAttemptOutCome.Active,
                    ActiveAttempt = resumeResponse.Data
                },
                200);

        }

       
        
    }
}
