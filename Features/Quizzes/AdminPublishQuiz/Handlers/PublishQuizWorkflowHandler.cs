using exam_system.Common.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Quizzes.Shared.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizWorkflowHandler : IRequestHandler<PublishQuizWorkflowCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizWorkflowHandler(ISender sender, IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(PublishQuizWorkflowCommand request, CancellationToken cancellationToken) =>
        _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var lifecycleResponse = await _sender.Send(
                new GetQuizLifecycleStateQuery(request.DiplomaId, request.QuizId), ct);
            if (!lifecycleResponse.Success)
                return RequestResponse.Fail(lifecycleResponse.StatusCode, lifecycleResponse.Errors);

            if (lifecycleResponse.Data is null)
            {
                return RequestResponse.Fail(500, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Quiz lifecycle state could not be loaded."]
                });
            }

            if (lifecycleResponse.Data.Status == QuizStatus.published)
                return await _sender.Send(new PublishQuizCommand(request.DiplomaId, request.QuizId), ct);

            var readinessResponse = await _sender.Send(new GetQuizReadinessQuery(request.QuizId), ct);
            if (!readinessResponse.Success)
                return RequestResponse.Fail(readinessResponse.StatusCode, readinessResponse.Errors);

            if (readinessResponse.Data is null)
            {
                return RequestResponse.Fail(500, new Dictionary<string, string[]>
                {
                    ["Quiz.Readiness"] = ["The readiness query returned no checklist results."]
                });
            }

            if (!readinessResponse.Data.IsReady)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.Readiness"] = readinessResponse.Data.Checks
                        .Select(check => $"{check.Name}: {(check.Passed ? "Passed" : "Failed")} - {check.Message}")
                        .ToArray()
                });
            }

            return await _sender.Send(new PublishQuizCommand(request.DiplomaId, request.QuizId), ct);
        }, cancellationToken);
}
