using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record BrowseDiplomasOrchestrator( Guid StudentId, int PageNumber, int PageSize ) : IRequest<RequestResponse<PaginatedResult<StudentDiplomaDto>>>;








public sealed class BrowseDiplomasOrchestratorHandler : IRequestHandler<BrowseDiplomasOrchestrator, RequestResponse<PaginatedResult<StudentDiplomaDto>>>
{
    private readonly IMediator _mediator;
    public BrowseDiplomasOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<RequestResponse<PaginatedResult<StudentDiplomaDto>>> Handle(BrowseDiplomasOrchestrator request, CancellationToken ct)
    {
        return _mediator.Send(new BrowseDiplomasQuery(request.StudentId, request.PageNumber, request.PageSize), ct);
    }
}
