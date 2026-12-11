using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Enums;
using exam_system.Persistence.DataAccess;

namespace exam_system.Features.Diplomas;

public sealed record GetDiplomaQuizzesOrchestrator(Guid Id, Guid StudentId) : IRequest<RequestResponse<List<StudentQuizDto>>>;

public sealed class GetDiplomaQuizzesOrchestratorHandler : IRequestHandler<GetDiplomaQuizzesOrchestrator, RequestResponse<List<StudentQuizDto>>>
{
    private readonly IMediator _mediator;
    private readonly IDiplomaRepository _repository;
    public GetDiplomaQuizzesOrchestratorHandler(IMediator mediator, IDiplomaRepository repository)
    {
        _mediator = mediator;
        _repository = repository;
    }

    public async Task<RequestResponse<List<StudentQuizDto>>> Handle(GetDiplomaQuizzesOrchestrator request, CancellationToken ct)
    {
        if (!await _repository.IsVisibleToStudentsAsync(request.Id, ct))
            return RequestResponse<List<StudentQuizDto>>.Failure(ErrorCode.DiplomaNotFound);

        var now = DateTime.UtcNow;
        var expiredIds = await _repository.GetExpiredAttemptsAsync(request.Id, request.StudentId, now, ct);
        foreach (var id in expiredIds)
        {
            var result = await _mediator.Send(new FinalizeAttemptCommand(id, AttemptFinalizationSource.automatic), ct);
            if (!result.Success)
                return RequestResponse<List<StudentQuizDto>>.Failure(ErrorCode.AttemptNotActive, result.Errors);
        }
        return await _mediator.Send(new GetDiplomaQuizzesQuery(request.Id, request.StudentId, now), ct);
    }
}
