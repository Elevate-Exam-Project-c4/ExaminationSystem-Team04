using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/diplomas")]
[Authorize]
public sealed class BrowseDiplomasController : ControllerBase
{
    private readonly IMediator _mediator;
    public BrowseDiplomasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Execute(CancellationToken ct)
    {
        var result = await _mediator.Send(new BrowseDiplomasOrchestrator(), ct);
        if (!result.IsSuccess) return DiplomaResponses.Failure(this, result);
        var view = RequestResponse<List<DiplomaViewModel>>.Succeed(result.Data!.Select(DiplomaViewModelMapper.ToViewModel).ToList());
        return Ok(DiplomaResponses.Endpoint(view));
    }
}
