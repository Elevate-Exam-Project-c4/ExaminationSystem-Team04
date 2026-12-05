namespace exam_system.Features.Attempts.StartAttempt.DTOs
{
    public class QuizForAttemptDTO
    {
       public Guid Id { get; set; }
       public string Title { get; set; } = string.Empty;
       public DateTime StartDate { get; set; }
       public DateTime EndDate { get; set; }
        public int DurationMinutes { get; set; }
        public int ? MaxtAttempts { get; set; }
        public Guid DipolmaId { get; set; }
        public decimal PassScore { get; set; }


    }
}
