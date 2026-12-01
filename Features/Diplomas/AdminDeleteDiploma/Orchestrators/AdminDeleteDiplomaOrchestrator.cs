using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class AdminDeleteDiplomaOrchestrator
{
    private readonly IMediator _mediator;

    public AdminDeleteDiplomaOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<EndpointResponse> Execute(Guid id, CancellationToken ct)
    {
        return await _mediator.Send(new DeleteDiplomaCommand(id), ct);
    }
}
