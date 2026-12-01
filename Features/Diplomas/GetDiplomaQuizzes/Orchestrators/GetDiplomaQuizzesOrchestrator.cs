using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class GetDiplomaQuizzesOrchestrator
{
    private readonly IMediator _mediator;

    public GetDiplomaQuizzesOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<List<StudentQuizDto>?> Execute(Guid id, CancellationToken ct)
    {
        return await _mediator.Send(new GetDiplomaQuizzesQuery(id), ct);
    }
}
