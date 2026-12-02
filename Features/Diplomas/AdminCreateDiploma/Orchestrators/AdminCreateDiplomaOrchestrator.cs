using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record AdminCreateDiplomaOrchestrator(DiplomaRequestDto Data) : IRequest<RequestResponse<DiplomaDto>>;

public sealed class AdminCreateDiplomaOrchestratorHandler : IRequestHandler<AdminCreateDiplomaOrchestrator, RequestResponse<DiplomaDto>>
{
    private readonly IMediator _mediator;
    public AdminCreateDiplomaOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<DiplomaDto>> Handle(AdminCreateDiplomaOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new CreateDiplomaCommand(request.Data), ct);
    }
}
