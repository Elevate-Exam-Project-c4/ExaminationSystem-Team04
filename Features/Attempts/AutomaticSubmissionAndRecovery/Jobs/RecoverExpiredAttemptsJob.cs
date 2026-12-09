using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs
{
    public class RecoverExpiredAttemptsJob
    {
        private readonly IMediator mediator;
        private readonly ILogger<RecoverExpiredAttemptsJob> logger;

        public RecoverExpiredAttemptsJob(IMediator mediator ,ILogger<RecoverExpiredAttemptsJob>logger)
        {
            this.mediator = mediator;
            this.logger = logger;
        }
        public async Task ExecuteAsync()
        {
            var response = await  mediator.Send(new GetExpiredAttemptByIdQuery());
            if(!response.Success || response.Data is null)
            {
                throw new InvalidOperationException(
                    "Failed to retrieve expired attempts.");
            }
            foreach(var attemptId in response.Data)
            {
                try
                {
                    var res = await mediator.Send(new FinalizeAttemptCommand(attemptId, Enums.AttemptFinalizationSource.automatic));
                    if (!res.Success)
                    {
                        logger.LogError(
                            "Failed to recover expired attempt {AttemptId}",
                            attemptId);
                    }
                }
                catch (Exception ex)
                {
                    
                    logger.LogError(
                        ex,
                        "Error recovering expired attempt {AttemptId}",
                        attemptId);
                }

            }
        }
    }
}
