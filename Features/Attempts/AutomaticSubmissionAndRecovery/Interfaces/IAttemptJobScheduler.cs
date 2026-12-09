namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Interfaces
{
    public interface IAttemptJobScheduler
    {
        string ScheduleAutoSubmit(Guid attemptId, DateTime attemptDeadline);
        void ScheduleReccuringExpiredAttemptsSubmit();
    }
}
