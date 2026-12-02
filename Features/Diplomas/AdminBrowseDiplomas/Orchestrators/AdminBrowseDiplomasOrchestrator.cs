using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record AdminBrowseDiplomasOrchestrator() : IRequest<RequestResponse<List<DiplomaDto>>>;

public sealed class AdminBrowseDiplomasOrchestratorHandler : IRequestHandler<AdminBrowseDiplomasOrchestrator, RequestResponse<List<DiplomaDto>>>
{
    private readonly IMediator _mediator;
    public AdminBrowseDiplomasOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<List<DiplomaDto>>> Handle(AdminBrowseDiplomasOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new AdminBrowseDiplomasQuery(), ct);
    }
}
