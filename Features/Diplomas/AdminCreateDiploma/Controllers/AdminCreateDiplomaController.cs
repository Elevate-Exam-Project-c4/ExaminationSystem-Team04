using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
//[Authorize(Roles = "Admin")]
public sealed class AdminCreateDiplomaController : ControllerBase
{
    private readonly IMediator _mediator;
    public AdminCreateDiplomaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Execute([FromBody] DiplomaRequestViewModel viewModel, CancellationToken ct)
    {
        var result = await _mediator.Send(new AdminCreateDiplomaOrchestrator(DiplomaViewModelMapper.ToDto(viewModel)), ct);
        if (!result.IsSuccess) return DiplomaResponses.Failure(this, result);
        var view = RequestResponse<DiplomaViewModel>.Succeed(DiplomaViewModelMapper.ToViewModel(result.Data!));
        return CreatedAtRoute("GetDiplomaById", new { id = view.Data!.Id }, DiplomaResponses.Endpoint(view, 201));
    }
}
