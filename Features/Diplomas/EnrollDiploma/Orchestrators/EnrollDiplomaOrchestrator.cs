using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Orchestrators;

public sealed record EnrollDiplomaOrchestrator(Guid DiplomaId, Guid StudentId)
    : IRequest<RequestResponse<int>>;

public sealed class EnrollDiplomaOrchestratorHandler
    : IRequestHandler<EnrollDiplomaOrchestrator, RequestResponse<int>>
{
    private readonly IMediator _mediator;

    public EnrollDiplomaOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<int>> Handle(EnrollDiplomaOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new EnrollDiplomaCommand(request.DiplomaId, request.StudentId), ct);
    }
}
