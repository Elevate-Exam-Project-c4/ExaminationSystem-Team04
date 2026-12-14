using System.Security.Claims;
using exam_system.Features.Diplomas;
using exam_system.Features.Diplomas.EnrollDiploma.Orchestrators;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.EnrollDiploma.Controllers;

[ApiController]
[Route("api/diplomas")]
// [Authorize(Roles = "Student")] // Restore when authentication is configured.
public sealed class EnrollDiplomaController : ControllerBase
{
    private readonly IMediator _mediator;

    public EnrollDiplomaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{id:guid}/enrollments")]
    public async Task<IActionResult> Execute(Guid id, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId) || studentId == Guid.Empty)
            return Unauthorized();

        var result = await _mediator.Send(new EnrollDiplomaOrchestrator(id, studentId), ct);
        if (!result.IsSuccess) return DiplomaResponses.Failure(this, result);
        return StatusCode(StatusCodes.Status201Created, DiplomaResponses.Endpoint(result, StatusCodes.Status201Created));
    }
}
