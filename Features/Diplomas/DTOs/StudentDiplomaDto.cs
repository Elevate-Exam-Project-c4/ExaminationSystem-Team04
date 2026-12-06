namespace exam_system.Features.Diplomas.DTOs
{
    public class StudentDiplomaDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public bool IsEnrolled { get; set; }
        public int PublishedQuizCount { get; set; }
        public int AttemptedQuizCount { get; set; }
        public int PassedQuizCount { get; set; }
        public bool IsCompleted { get; set; }
    }
}
