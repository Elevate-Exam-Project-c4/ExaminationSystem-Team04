using exam_system.Domain.Entities.Identity;
using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetTotalRegisteredUsersQueryHandler
    : IRequestHandler<GetTotalRegisteredUsersQuery, RequestResponse<int>>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public GetTotalRegisteredUsersQueryHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<RequestResponse<int>> Handle(
        GetTotalRegisteredUsersQuery request,
        CancellationToken cancellationToken)
    {
        var total = await _userManager.Users
            .AsNoTracking()
            .Where(user => !user.IsDeleted)
            .CountAsync(cancellationToken);

        return RequestResponse<int>.OK(total);
    }
}
