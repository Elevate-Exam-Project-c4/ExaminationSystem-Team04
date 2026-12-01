using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class AdminUpdateDiplomaOrchestrator
{
    private readonly IMediator _mediator;

    public AdminUpdateDiplomaOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<EndpointResponse<DiplomaDto>> Execute(Guid id, DiplomaRequestDto dto, CancellationToken ct)
    {
        return await _mediator.Send(new UpdateDiplomaCommand(id, dto), ct);
    }
}
