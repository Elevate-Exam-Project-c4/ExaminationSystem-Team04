using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetTotalRegisteredUsersQueryHandler
    : IRequestHandler<GetTotalRegisteredUsersQuery, RequestResponse<int>>
{
    private readonly AppDbContext _context;

    public GetTotalRegisteredUsersQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RequestResponse<int>> Handle(
        GetTotalRegisteredUsersQuery request,
        CancellationToken cancellationToken)
    {
        var total = await _context.Users
            .AsNoTracking()
            .Where(user => !user.IsDeleted)
            .CountAsync(cancellationToken);

        return RequestResponse<int>.OK(total);
    }
}
