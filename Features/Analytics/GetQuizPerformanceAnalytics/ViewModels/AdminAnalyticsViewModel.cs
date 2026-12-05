namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModels;

public class AdminAnalyticsViewModel
{
    public  List<QuizPerformanceAnalyticsVM> quizPerformanceAnalyticsVMs { get; set; } = new();
    public  List<DailyAttemptCountVM> dailyAttemptCountVMs { get; set; } = new();



}