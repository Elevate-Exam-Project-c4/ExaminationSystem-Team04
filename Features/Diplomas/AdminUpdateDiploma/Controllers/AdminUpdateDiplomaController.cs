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
public sealed class AdminUpdateDiplomaController : ControllerBase
{
    private readonly IMediator _mediator;
    public AdminUpdateDiplomaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Execute(Guid id, [FromBody] DiplomaRequestViewModel viewModel, CancellationToken ct)
    {
        var result = await _mediator.Send(new AdminUpdateDiplomaOrchestrator(id, DiplomaViewModelMapper.ToDto(viewModel)), ct);
        if (!result.IsSuccess) return DiplomaResponses.Failure(this, result);
        var view = RequestResponse<DiplomaViewModel>.Succeed(DiplomaViewModelMapper.ToViewModel(result.Data!));
        return Ok(DiplomaResponses.Endpoint(view));
    }
}
