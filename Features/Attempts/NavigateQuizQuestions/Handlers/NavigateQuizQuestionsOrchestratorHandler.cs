using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Enums;
using exam_system.Features.Attempts.NavigateQuizQuestions.Commands;
using exam_system.Features.Attempts.NavigateQuizQuestions.DTOs;
using exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;
using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Handlers;

public class NavigateQuizQuestionsOrchestratorHandler(IMediator mediator)
    : IRequestHandler<NavigateQuizQuestionsOrchestrator, RequestResponse<NavigateQuizQuestionsResultDto>>
{
    public async Task<RequestResponse<NavigateQuizQuestionsResultDto>> Handle(
        NavigateQuizQuestionsOrchestrator request,
        CancellationToken cancellationToken)
    {
        var moved = await mediator.Send(
            new NavigateAttemptCommand(
                request.AttemptId,
                request.StudentId,
                request.CurrentQuestionId,
                request.Direction,
                request.TargetQuestionNumber,
                request.NavigationRevision),
            cancellationToken);


        if (moved.ErrorCode == ErrorCode.AttemptDeadlineExpired)
        {
            var finalized = await mediator.Send(
                new FinalizeAttemptCommand(request.AttemptId, AttemptFinalizationSource.automatic),
                cancellationToken);

            var message = finalized.Success
                ? "The attempt deadline has passed. Navigation was rejected and the attempt has been finalized."
                : "The attempt deadline has passed. Navigation was rejected. Finalization has not completed yet; the attempt will be finalized automatically, reload to see its final status.";

            return new RequestResponse<NavigateQuizQuestionsResultDto>
            {
                StatusCode = 409,
                ErrorCode = ErrorCode.AttemptDeadlineExpired,
                Errors = new Dictionary<string, string[]> { ["attempt"] = [message] }
            };
        }

        if (!moved.Success)
            return RequestResponse<NavigateQuizQuestionsResultDto>.Fail(moved.StatusCode, moved.Errors);

        var read = await mediator.Send(
            new GetCurrentAttemptQuestionQuery(request.AttemptId, request.StudentId),
            cancellationToken);

        var readCompleted = read.Success && read.Data is not null;

        var result = new NavigateQuizQuestionsResultDto
        {
            PositionUpdated = true,
            QuestionReadCompleted = readCompleted,
            Question = readCompleted ? read.Data : null,
            ReadError = readCompleted
                ? null
                : "The position was saved, but the question could not be read. Reload the current question."
        };

        return RequestResponse<NavigateQuizQuestionsResultDto>.OK(result);
    }
}
