namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;

public class AdminAnalyticsDTO
{
    public List<QuizPerformanceAnalyticsDTO> AverageScoreByDiploma { get; set; } = new();
    public List<DailyAttemptCountDto> DailyAttempts { get; set; } = new();
}
