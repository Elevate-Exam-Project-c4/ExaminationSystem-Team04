
using exam_system.Features.Attempts.AnswerQuestion.Commands;
using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using exam_system.Features.Attempts.AnswerQuestion.Queries;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Enums;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers;

public class AnswerQuestionOrchestratorHandler(IMediator mediator)
    : IRequestHandler<AnswerQuestionOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        AnswerQuestionOrchestrator request,
        CancellationToken cancellationToken)
    {
        // 1. Get attempt owner
        var owner = await mediator.Send(
            new GetAttemptOwnerQuery(request.AttemptId),
            cancellationToken);

        if (!owner.Success)
            return RequestResponse.Fail(owner.StatusCode, owner.Errors);

        // 2. Verify ownership
        if (owner.Data != request.StudentId)
        {
            return RequestResponse.Fail(
                403,
                new Dictionary<string, string[]>
                {
                    ["attempt"] =
                    ["You are not authorized to answer this attempt."]
                });
        }

        // 3. Get snapshot question and its options
        var target = await mediator.Send(
            new GetAnswerTargetQuery(
                request.AttemptId,
                request.QuestionId),
            cancellationToken);

        if (!target.Success || target.Data is null)
            return RequestResponse.Fail(
                target.StatusCode,
                target.Errors);

        // 4. Validate selected option
        if (request.SelectedOptionId is { } optionId &&
            !target.Data.OptionIds.Contains(optionId))
        {
            return RequestResponse.Fail(
                400,
                new Dictionary<string, string[]>
                {
                    ["selectedOptionId"] =
                    ["The option does not belong to this question."]
                });
        }

        // 5. Save answer
        var saved = await mediator.Send(
            new SaveAttemptAnswerCommand(
                request.AttemptId,
                request.StudentId,
                request.QuestionId,
                target.Data.OrderIndex,
                request.SelectedOptionId,
                request.NavigationRevision,
                request.AnswerRevision),
            cancellationToken);

        // 6. Handle expired deadline
        if (saved.ErrorCode == ErrorCode.AttemptDeadlineExpired)
        {
            var finalizationResult = await mediator.Send(
                new FinalizeAttemptCommand(
                    request.AttemptId,
                    AttemptFinalizationSource.automatic),
                cancellationToken);

            // Do not claim finalization succeeded if it actually failed.
            if (!finalizationResult.Success)
            {
                return RequestResponse.Fail(
                    503,
                    new Dictionary<string, string[]>
                    {
                        ["attempt"] =
                        [
                            "The answer was rejected because the deadline passed, but timeout finalization could not be completed. Please reload and retry."
                        ]
                    });
            }
        }

        return saved;
    }
}
