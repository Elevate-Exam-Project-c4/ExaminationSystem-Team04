using exam_system.Domain.Entities.Identity;
using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetActiveUsersTodayQueryHandler
    : IRequestHandler<GetActiveUsersTodayQuery, RequestResponse<int>>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public GetActiveUsersTodayQueryHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<RequestResponse<int>> Handle(
        GetActiveUsersTodayQuery request,
        CancellationToken cancellationToken)
    {
        var utcToday = DateTime.UtcNow.Date;
        var utcTomorrow = utcToday.AddDays(1);

        var total = await _userManager.Users
            .AsNoTracking()
            .Where(user => !user.IsDeleted &&
                user.LastActivityAt >= utcToday &&
                user.LastActivityAt < utcTomorrow)
            .CountAsync(cancellationToken);

        return RequestResponse<int>.OK(total);
    }
}
