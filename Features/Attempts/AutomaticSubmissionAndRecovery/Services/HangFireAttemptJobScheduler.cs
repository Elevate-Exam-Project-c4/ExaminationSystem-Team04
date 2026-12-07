using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using Hangfire;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Services
{
    public class HangFireAttemptJobScheduler : IAttemptJobScheduler
    {
        private readonly IBackgroundJobClient backgroundJobClient;
        private readonly IRecurringJobManager recurringJobManager;

        public HangFireAttemptJobScheduler(IBackgroundJobClient backgroundJobClient ,IRecurringJobManager recurringJobManager )
        {
            this.backgroundJobClient = backgroundJobClient;
            this.recurringJobManager = recurringJobManager;
        }

        public void ScheduleReccuringExpiredAttemptsSubmit()
        {
            recurringJobManager.AddOrUpdate<RecoverExpiredAttemptsJob>("recover-expired-attempts", job => job.ExecuteAsync(), Cron.Hourly);
        }

        public string ScheduleAutoSubmit(Guid attemptId, DateTime attemptDeadline)
        {
            // how many time it will wait before execute the job.
            var delay = attemptDeadline - DateTime.UtcNow;
            if(delay < TimeSpan.Zero)
            {
                delay = TimeSpan.Zero;
            }
            return backgroundJobClient.Schedule<AutoSubmitAttemptJob>(job => job.ExcuteAsync(attemptId), delay);

            
        }
    }
}
