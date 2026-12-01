using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class AdminGetDiplomaDetailOrchestrator
{
    private readonly IMediator _mediator;

    public AdminGetDiplomaDetailOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<DiplomaDto?> Execute(Guid id, CancellationToken ct)
    {
        return await _mediator.Send(new AdminGetDiplomaQuery(id), ct);
    }
}
