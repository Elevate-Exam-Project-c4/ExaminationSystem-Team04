using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Analytics.AdminDashboard.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.AdminDashboard.Controllers;

[ApiController]
[Route("api/admin/dashboard")]
[Authorize(Roles = "Admin")]
public sealed class AdminDashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminDashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAdminDashboardSnapshotOrchestrator(), cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode,
                EndpointResponse.Fail(result.StatusCode, "Failed to load admin dashboard.", result.Errors));
        }

        var vm = new AdminDashboardSnapshotViewModel
        {
            TotalRegisteredUsers = result.Data!.TotalRegisteredUsers,
            ActiveUsersToday = result.Data.ActiveUsersToday,
            TotalDiplomas = result.Data.TotalDiplomas,
            TotalQuizzes = result.Data.TotalQuizzes,
            TotalAttempts = result.Data.TotalAttempts,
            OverallPassRate = result.Data.OverallPassRate
        };

        return Ok(EndpointResponse<AdminDashboardSnapshotViewModel>.OK(
            vm, 200, "Admin dashboard loaded successfully."));
    }
}
