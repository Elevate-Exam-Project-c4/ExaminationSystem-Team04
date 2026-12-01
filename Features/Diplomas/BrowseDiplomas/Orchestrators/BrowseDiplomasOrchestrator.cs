using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class BrowseDiplomasOrchestrator
{
    private readonly IMediator _mediator;

    public BrowseDiplomasOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<List<DiplomaDto>> Execute(CancellationToken ct)
    {
        return await _mediator.Send(new BrowseDiplomasQuery(), ct);
    }
}
