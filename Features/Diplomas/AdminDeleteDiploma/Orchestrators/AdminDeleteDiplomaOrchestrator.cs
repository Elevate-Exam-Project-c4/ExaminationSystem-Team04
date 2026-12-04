using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record AdminDeleteDiplomaOrchestrator(Guid Id) : IRequest<RequestResponse<bool>>;

public sealed class AdminDeleteDiplomaOrchestratorHandler : IRequestHandler<AdminDeleteDiplomaOrchestrator, RequestResponse<bool>>
{
    private readonly IMediator _mediator;
    public AdminDeleteDiplomaOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<bool>> Handle(AdminDeleteDiplomaOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new DeleteDiplomaCommand(request.Id), ct);
    }
}
