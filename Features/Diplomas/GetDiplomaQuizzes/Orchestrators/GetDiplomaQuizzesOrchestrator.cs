using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record GetDiplomaQuizzesOrchestrator(Guid Id) : IRequest<RequestResponse<List<StudentQuizDto>>>;

public sealed class GetDiplomaQuizzesOrchestratorHandler : IRequestHandler<GetDiplomaQuizzesOrchestrator, RequestResponse<List<StudentQuizDto>>>
{
    private readonly IMediator _mediator;
    public GetDiplomaQuizzesOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<List<StudentQuizDto>>> Handle(GetDiplomaQuizzesOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new GetDiplomaQuizzesQuery(request.Id), ct);
    }
}
