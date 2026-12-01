using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/diplomas")]
[Authorize]
public sealed class BrowseDiplomasController : ControllerBase
{
    private readonly BrowseDiplomasOrchestrator _orchestrator;

    public BrowseDiplomasController(BrowseDiplomasOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet]
    public async Task<ActionResult<List<DiplomaViewModel>>> Execute(CancellationToken ct)
    {
        var result = await _orchestrator.Execute(ct);
        return Ok(result.Select(DiplomaViewModelMapper.ToViewModel).ToList());
    }
}
