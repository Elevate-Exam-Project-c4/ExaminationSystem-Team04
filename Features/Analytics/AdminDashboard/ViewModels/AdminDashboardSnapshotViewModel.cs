namespace exam_system.Features.Analytics.AdminDashboard.ViewModels;

public sealed class AdminDashboardSnapshotViewModel
{
    public int TotalRegisteredUsers { get; set; }
    public int ActiveUsersToday { get; set; }
    public int TotalDiplomas { get; set; }
    public int TotalQuizzes { get; set; }
    public int TotalAttempts { get; set; }
    public decimal OverallPassRate { get; set; }
}
