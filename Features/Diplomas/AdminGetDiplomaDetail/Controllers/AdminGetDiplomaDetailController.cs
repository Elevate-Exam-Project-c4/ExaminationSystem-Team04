using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
[Authorize(Roles = "Admin")]
public sealed class AdminGetDiplomaDetailController : ControllerBase
{
    private readonly AdminGetDiplomaDetailOrchestrator _orchestrator;

    public AdminGetDiplomaDetailController(AdminGetDiplomaDetailOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet("{id:guid}", Name = "GetDiplomaById")]
    public async Task<ActionResult<DiplomaViewModel>> Execute(Guid id, CancellationToken ct)
    {
        var result = await _orchestrator.Execute(id, ct);
        if (result is null) return NotFound();
        return Ok(DiplomaViewModelMapper.ToViewModel(result));
    }
}
