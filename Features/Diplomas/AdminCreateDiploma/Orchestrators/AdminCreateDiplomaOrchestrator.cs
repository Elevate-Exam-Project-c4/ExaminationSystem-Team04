using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class AdminCreateDiplomaOrchestrator
{
    private readonly IMediator _mediator;

    public AdminCreateDiplomaOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<EndpointResponse<DiplomaDto>> Execute(DiplomaRequestDto dto, CancellationToken ct)
    {
        return await _mediator.Send(new CreateDiplomaCommand(dto), ct);
    }
}
