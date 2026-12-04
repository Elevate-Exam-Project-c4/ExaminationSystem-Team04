using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Orchestrators;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Handlers;

public class GetQuizReadinessHandler
    : IRequestHandler<GetQuizReadinessQuery, RequestResponse<QuizReadinessDto>>
{
    private readonly GetQuizReadinessOrchestrator _orchestrator;

    public GetQuizReadinessHandler(
        GetQuizReadinessOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    public async Task<RequestResponse<QuizReadinessDto>> Handle(
        GetQuizReadinessQuery request,
        CancellationToken cancellationToken)
    {
        return await _orchestrator.GetQuizReadinessAsync(
            request.QuizId,
            cancellationToken);
    }
}