namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;

public class QuizPerformanceAnalyticsDTO
{
   public decimal AverageScore { get; set; }
   public Guid? DiplomaId { get; set; }
   public string DiplomaName { get; set; } = string.Empty;

    public int AttemptCount { get; set; }




}
