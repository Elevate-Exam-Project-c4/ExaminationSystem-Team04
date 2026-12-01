using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
[Authorize(Roles = "Admin")]
public sealed class AdminBrowseDiplomasController : ControllerBase
{
    private readonly AdminBrowseDiplomasOrchestrator _orchestrator;

    public AdminBrowseDiplomasController(AdminBrowseDiplomasOrchestrator orchestrator)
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
