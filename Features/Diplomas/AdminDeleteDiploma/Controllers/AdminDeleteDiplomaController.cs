using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
//[Authorize(Roles = "Admin")]
public sealed class AdminDeleteDiplomaController : ControllerBase
{
    private readonly IMediator _mediator;
    public AdminDeleteDiplomaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Execute(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new AdminDeleteDiplomaOrchestrator(id), ct);
        if (!result.IsSuccess) return DiplomaResponses.Failure(this, result);
        return NoContent();
    }
}
