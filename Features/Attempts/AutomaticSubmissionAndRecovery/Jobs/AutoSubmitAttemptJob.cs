using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Enums;
using exam_system.Features.Attempts.StartAttempt.Handlers;
using MediatR;
using Org.BouncyCastle.Security;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs
{
    public class AutoSubmitAttemptJob
    {
        private readonly IMediator mediator;

        public AutoSubmitAttemptJob(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public async Task ExcuteAsync(Guid attemptId)
        {
            var response = await mediator.Send(new FinalizeAttemptCommand(attemptId, AttemptFinalizationSource.automatic));
            if(!response.Success)
            {
                throw new InvalidOperationException($"Failed To Automatically Finalize the attempt {attemptId}");
            }
        }
    }
}
