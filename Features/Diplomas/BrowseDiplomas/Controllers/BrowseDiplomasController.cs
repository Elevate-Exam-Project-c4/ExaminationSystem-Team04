using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/diplomas")]
// [Authorize(Roles = "Student")] // Restore when authentication is configured.
public sealed class BrowseDiplomasController : ControllerBase
{
    private readonly IMediator _mediator;
    public BrowseDiplomasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Execute(  [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var studentIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(studentIdValue, out var studentId))
        {
            return Unauthorized();
        }
        var result = await _mediator.Send(new BrowseDiplomasOrchestrator(studentId, pageNumber, pageSize), ct); 

        if (!result.IsSuccess)
        {
            return DiplomaResponses.Failure(this, result);
        }

        return Ok(DiplomaResponses.Endpoint(result));
    }
}
