using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record BrowseDiplomasOrchestrator() : IRequest<RequestResponse<List<DiplomaDto>>>;

public sealed class BrowseDiplomasOrchestratorHandler : IRequestHandler<BrowseDiplomasOrchestrator, RequestResponse<List<DiplomaDto>>>
{
    private readonly IMediator _mediator;
    public BrowseDiplomasOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<List<DiplomaDto>>> Handle(BrowseDiplomasOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new BrowseDiplomasQuery(), ct);
    }
}
