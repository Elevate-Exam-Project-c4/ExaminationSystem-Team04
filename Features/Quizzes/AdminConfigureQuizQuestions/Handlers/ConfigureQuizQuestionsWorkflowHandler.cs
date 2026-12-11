using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;

public class ConfigureQuizQuestionsWorkflowHandler(IMediator mediator)
    : IRequestHandler<
        ConfigureQuizQuestionsWorkflowRequest,
        RequestResponse<ConfigureQuizQuestionsResponseDto>>
{
    public async Task<RequestResponse<ConfigureQuizQuestionsResponseDto>> Handle(
        ConfigureQuizQuestionsWorkflowRequest request,
        CancellationToken cancellationToken)
    {
        var commandResponse = await mediator.Send(
            new ConfigureQuizQuestionsCommand(request.QuizId, request.Questions),
            cancellationToken);

        if (!commandResponse.Success)
            return RequestResponse<ConfigureQuizQuestionsResponseDto>.Fail(
                commandResponse.StatusCode,
                commandResponse.Errors);

        var membershipResponse = await mediator.Send(
            new GetQuizQuestionsQuery(request.QuizId),
            cancellationToken);

        var readinessResponse = await mediator.Send(
            new GetQuizReadinessQuery(request.QuizId),
            cancellationToken);

        var response = new ConfigureQuizQuestionsResponseDto
        {
            QuizId = request.QuizId,
            Questions = membershipResponse.Success && membershipResponse.Data is not null
                ? membershipResponse.Data
                : request.Questions,
            ReadinessCheckCompleted = readinessResponse.Success,
            Readiness = readinessResponse.Data,
            ReadinessError = readinessResponse.Success
                ? null
                : "Questions were configured successfully, but readiness could not be checked."
        };

        return RequestResponse<ConfigureQuizQuestionsResponseDto>.OK(response);
    }
}