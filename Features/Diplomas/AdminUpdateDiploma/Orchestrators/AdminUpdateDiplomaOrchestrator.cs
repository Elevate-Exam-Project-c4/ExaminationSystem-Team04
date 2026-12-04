using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record AdminUpdateDiplomaOrchestrator(Guid Id, DiplomaRequestDto Data) : IRequest<RequestResponse<Guid>>;

public sealed class AdminUpdateDiplomaOrchestratorHandler : IRequestHandler<AdminUpdateDiplomaOrchestrator, RequestResponse<Guid>>
{
    private readonly IMediator _mediator;
    public AdminUpdateDiplomaOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<Guid>> Handle(AdminUpdateDiplomaOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new UpdateDiplomaCommand(request.Id, request.Data), ct);
    }
}
