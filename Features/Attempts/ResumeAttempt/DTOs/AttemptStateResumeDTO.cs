namespace exam_system.Features.Attempts.ResumeAttempt.DTOs
{
    public class AttemptStateResumeDTO
    {
       public Guid AttemptId { get; set; }
      public Guid StudentId { get; set; }
      public bool IsInProgress { get; set; }
        public DateTime AttemptDeadline { get; set; }
    }
}
