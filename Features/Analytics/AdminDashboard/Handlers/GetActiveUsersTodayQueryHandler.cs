using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetActiveUsersTodayQueryHandler
    : IRequestHandler<GetActiveUsersTodayQuery, RequestResponse<int>>
{
    private readonly AppDbContext _context;

    public GetActiveUsersTodayQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RequestResponse<int>> Handle(
        GetActiveUsersTodayQuery request,
        CancellationToken cancellationToken)
    {
        var utcToday = DateTime.UtcNow.Date;
        var utcTomorrow = utcToday.AddDays(1);

        var total = await _context.Users
            .AsNoTracking()
            .Where(user => !user.IsDeleted &&
                user.LastActivityAt >= utcToday &&
                user.LastActivityAt < utcTomorrow)
            .CountAsync(cancellationToken);

        return RequestResponse<int>.OK(total);
    }
}
