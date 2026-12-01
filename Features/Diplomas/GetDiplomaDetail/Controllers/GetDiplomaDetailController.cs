using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/diplomas")]
[Authorize]
public sealed class GetDiplomaDetailController : ControllerBase
{
    private readonly GetDiplomaDetailOrchestrator _orchestrator;

    public GetDiplomaDetailController(GetDiplomaDetailOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DiplomaViewModel>> Execute(Guid id, CancellationToken ct)
    {
        var result = await _orchestrator.Execute(id, ct);
        if (result is null) return NotFound();
        return Ok(DiplomaViewModelMapper.ToViewModel(result));
    }
}
