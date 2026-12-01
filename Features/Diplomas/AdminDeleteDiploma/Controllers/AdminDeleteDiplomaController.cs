using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
[Authorize(Roles = "Admin")]
public sealed class AdminDeleteDiplomaController : ControllerBase
{
    private readonly AdminDeleteDiplomaOrchestrator _orchestrator;

    public AdminDeleteDiplomaController(AdminDeleteDiplomaOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Execute(Guid id, CancellationToken ct)
    {
        var result = await _orchestrator.Execute(id, ct);
        if (result.StatusCode == 404) return NotFound();
        if (result.StatusCode == 409) return Conflict(new { message = result.Message });
        return NoContent();
    }
}
