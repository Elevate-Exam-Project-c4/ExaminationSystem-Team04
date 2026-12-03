namespace exam_system.Features.Attempts.StartAttempt.DTOs
{
    public class StudentActiveAttemptDTO
    {
       public  Guid AttemptId { get; set; }
       public Guid QuizId { get; set; }
       public DateTime AttemptDeadline { get; set; }
    }
}
