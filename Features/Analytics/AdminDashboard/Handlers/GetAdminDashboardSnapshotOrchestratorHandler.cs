using exam_system.Features.Analytics.AdminDashboard.DTOs;
using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetAdminDashboardSnapshotOrchestratorHandler
    : IRequestHandler<GetAdminDashboardSnapshotOrchestrator, RequestResponse<AdminDashboardSnapshotDto>>
{
    private const string CacheKey = "admin-dashboard-snapshot";
    private readonly IMediator _mediator;
    private readonly IMemoryCache _cache;

    public GetAdminDashboardSnapshotOrchestratorHandler(IMediator mediator, IMemoryCache cache)
    {
        _mediator = mediator;
        _cache = cache;
    }

    public async Task<RequestResponse<AdminDashboardSnapshotDto>> Handle(
        GetAdminDashboardSnapshotOrchestrator request,
        CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(CacheKey, out AdminDashboardSnapshotDto? cached) && cached is not null)
            return RequestResponse<AdminDashboardSnapshotDto>.OK(cached);

        var totalUsers = await _mediator.Send(new GetTotalRegisteredUsersQuery(), cancellationToken);
        if (!totalUsers.Success)
            return RequestResponse<AdminDashboardSnapshotDto>.Fail(totalUsers.StatusCode, totalUsers.Errors);

        var activeUsers = await _mediator.Send(new GetActiveUsersTodayQuery(), cancellationToken);
        if (!activeUsers.Success)
            return RequestResponse<AdminDashboardSnapshotDto>.Fail(activeUsers.StatusCode, activeUsers.Errors);

        var totalDiplomas = await _mediator.Send(new GetTotalDiplomasQuery(), cancellationToken);
        if (!totalDiplomas.Success)
            return RequestResponse<AdminDashboardSnapshotDto>.Fail(totalDiplomas.StatusCode, totalDiplomas.Errors);

        var totalQuizzes = await _mediator.Send(new GetTotalQuizzesQuery(), cancellationToken);
        if (!totalQuizzes.Success)
            return RequestResponse<AdminDashboardSnapshotDto>.Fail(totalQuizzes.StatusCode, totalQuizzes.Errors);

        var totalAttempts = await _mediator.Send(new GetTotalAttemptsQuery(), cancellationToken);
        if (!totalAttempts.Success)
            return RequestResponse<AdminDashboardSnapshotDto>.Fail(totalAttempts.StatusCode, totalAttempts.Errors);

        var passRate = await _mediator.Send(new GetOverallPassRateQuery(), cancellationToken);
        if (!passRate.Success)
            return RequestResponse<AdminDashboardSnapshotDto>.Fail(passRate.StatusCode, passRate.Errors);

        var snapshot = new AdminDashboardSnapshotDto(
            totalUsers.Data,
            activeUsers.Data,
            totalDiplomas.Data,
            totalQuizzes.Data,
            totalAttempts.Data,
            passRate.Data);

        _cache.Set(CacheKey, snapshot, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });

        return RequestResponse<AdminDashboardSnapshotDto>.OK(snapshot);
    }
}
