using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/diplomas")]
[Authorize]
public sealed class GetDiplomaQuizzesController : ControllerBase
{
    private readonly GetDiplomaQuizzesOrchestrator _orchestrator;

    public GetDiplomaQuizzesController(GetDiplomaQuizzesOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet("{id:guid}/quizzes")]
    public async Task<ActionResult<List<StudentQuizViewModel>>> Execute(Guid id, CancellationToken ct)
    {
        var result = await _orchestrator.Execute(id, ct);
        if (result is null) return NotFound();
        return Ok(result.Select(DiplomaViewModelMapper.ToViewModel).ToList());
    }
}
