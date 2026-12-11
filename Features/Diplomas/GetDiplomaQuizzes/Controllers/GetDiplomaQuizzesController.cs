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
public sealed class GetDiplomaQuizzesController : ControllerBase
{
    private readonly IMediator _mediator;
    public GetDiplomaQuizzesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}/quizzes")]
    public async Task<IActionResult> Execute(Guid id, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId)) return Unauthorized();
        var result = await _mediator.Send(new GetDiplomaQuizzesOrchestrator(id, studentId), ct);
        if (!result.IsSuccess) return DiplomaResponses.Failure(this, result);
        var view = RequestResponse<List<StudentQuizViewModel>>.Succeed(result.Data!.Select(DiplomaViewModelMapper.ToViewModel).ToList());
        return Ok(DiplomaResponses.Endpoint(view));
    }
}
