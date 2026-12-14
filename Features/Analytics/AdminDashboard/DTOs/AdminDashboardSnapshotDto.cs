namespace exam_system.Features.Analytics.AdminDashboard.DTOs;

public sealed record AdminDashboardSnapshotDto(
    int TotalRegisteredUsers,
    int ActiveUsersToday,
    int TotalDiplomas,
    int TotalQuizzes,
    int TotalAttempts,
    decimal OverallPassRate);
