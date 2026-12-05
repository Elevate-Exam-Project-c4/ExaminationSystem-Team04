namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModels
{
    public class QuizPerformanceAnalyticsVM
    {
        public decimal AverageScore { get; set; }
        public Guid? DiplomaId { get; set; }
        public string DiplomaName { get; set; } = string.Empty;

        public int AttemptCount { get; set; }
    }
}
