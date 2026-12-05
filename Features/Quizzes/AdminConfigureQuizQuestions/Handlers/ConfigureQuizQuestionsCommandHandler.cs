
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers;

public class ConfigureQuizQuestionsCommandHandler
    : IRequestHandler<
        ConfigureQuizQuestionsCommand,
        RequestResponse<ConfigureQuizQuestionsResponseDto>>
{
    private readonly ConfigureQuizQuestionsOrchestrator _orchestrator;
    private readonly IMediator _mediator;

    public ConfigureQuizQuestionsCommandHandler(
        ConfigureQuizQuestionsOrchestrator orchestrator,
        IMediator mediator)
    {
        _orchestrator = orchestrator;
        _mediator = mediator;
    }

    public async Task<RequestResponse<ConfigureQuizQuestionsResponseDto>> Handle(
        ConfigureQuizQuestionsCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Configure quiz questions and persist changes.
        var configurationResult = await _orchestrator.ExecuteAsync(
            request.QuizId,
            request.Questions,
            cancellationToken);

        // 2. Stop if configuration failed.
        if (!configurationResult.Success)
        {
            return configurationResult;
        }

        // 3. Calculate readiness using EXAM-16.
        var readinessResult = await _mediator.Send(
            new GetQuizReadinessQuery(request.QuizId),
            cancellationToken);

        // 4. If readiness could not be retrieved,
        // configuration is still saved successfully.
        if (!readinessResult.Success)
        {
            configurationResult.Data.IsReadinessAvailable = false;
            configurationResult.Data.IsReadyForPublication = false;

            return configurationResult;
        }

        // 5. Add the readiness result to the configuration response.
        configurationResult.Data.IsReadinessAvailable = true;

        configurationResult.Data.IsReadyForPublication =
            readinessResult.Data.IsReady;

        return configurationResult;
    }
}
