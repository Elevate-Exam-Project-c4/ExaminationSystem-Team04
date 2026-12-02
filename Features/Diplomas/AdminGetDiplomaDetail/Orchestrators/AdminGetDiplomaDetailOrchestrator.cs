using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record AdminGetDiplomaDetailOrchestrator(Guid Id) : IRequest<RequestResponse<DiplomaDto>>;

public sealed class AdminGetDiplomaDetailOrchestratorHandler : IRequestHandler<AdminGetDiplomaDetailOrchestrator, RequestResponse<DiplomaDto>>
{
    private readonly IMediator _mediator;
    public AdminGetDiplomaDetailOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<DiplomaDto>> Handle(AdminGetDiplomaDetailOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new AdminGetDiplomaQuery(request.Id), ct);
    }
}
