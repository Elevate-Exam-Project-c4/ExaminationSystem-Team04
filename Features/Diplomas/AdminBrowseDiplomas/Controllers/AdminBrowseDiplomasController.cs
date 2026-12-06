using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
[Authorize(Roles = "Admin")]
public sealed class AdminBrowseDiplomasController : ControllerBase
{
    private readonly IMediator _mediator;
    public AdminBrowseDiplomasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Execute(CancellationToken ct)
    {
        var result = await _mediator.Send(new AdminBrowseDiplomasOrchestrator(), ct);
        if (!result.IsSuccess) return DiplomaResponses.Failure(this, result);
        var view = RequestResponse<List<DiplomaViewModel>>.Succeed(result.Data!.Select(DiplomaViewModelMapper.ToViewModel).ToList());
        return Ok(DiplomaResponses.Endpoint(view));
    }
}
