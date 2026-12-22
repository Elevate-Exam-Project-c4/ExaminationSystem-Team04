using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed record GetDiplomaDetailOrchestrator(Guid Id, Guid StudentId) : IRequest<RequestResponse<StudentDiplomaDetailDto>>;

public sealed class GetDiplomaDetailOrchestratorHandler : IRequestHandler<GetDiplomaDetailOrchestrator, RequestResponse<StudentDiplomaDetailDto>>
{
    private readonly IMediator _mediator;
    public GetDiplomaDetailOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResponse<StudentDiplomaDetailDto>> Handle(GetDiplomaDetailOrchestrator request, CancellationToken ct)
    {
        var diploma = await _mediator.Send(new GetDiplomaQuery(request.Id), ct);
        if (!diploma.IsSuccess)
            return RequestResponse<StudentDiplomaDetailDto>.Failure(diploma.ErrorCode, diploma.Errors);
        var quizzes = await _mediator.Send(new GetDiplomaQuizzesOrchestrator(request.Id, request.StudentId), ct);
        if (!quizzes.IsSuccess)
            return RequestResponse<StudentDiplomaDetailDto>.Failure(quizzes.ErrorCode, quizzes.Errors);
        return RequestResponse<StudentDiplomaDetailDto>.Succeed(new StudentDiplomaDetailDto
        {
            Id = diploma.Data!.Id, Title = diploma.Data.Title, Description = diploma.Data.Description,
            Quizzes = quizzes.Data!
        });
    }
}
