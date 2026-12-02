using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record GetDiplomaDetailOrchestrator(Guid Id) : IRequest<RequestResponse<DiplomaDto>>;

public sealed class GetDiplomaDetailOrchestratorHandler : IRequestHandler<GetDiplomaDetailOrchestrator, RequestResponse<DiplomaDto>>
{
    private readonly IMediator _mediator;
    public GetDiplomaDetailOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<DiplomaDto>> Handle(GetDiplomaDetailOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new GetDiplomaQuery(request.Id), ct);
    }
}
