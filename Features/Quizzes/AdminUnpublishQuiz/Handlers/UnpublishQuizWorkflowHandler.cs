using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.Shared.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizWorkflowHandler : IRequestHandler<UnpublishQuizWorkflowCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IUnitOfWork _unitOfWork;

    public UnpublishQuizWorkflowHandler(ISender sender, IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(
        UnpublishQuizWorkflowCommand request,
        CancellationToken cancellationToken) =>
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

            if (lifecycleResponse.Data.HasInProgressAttempts)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.ActiveAttempts"] = ["Attempts must be finalized before unpublishing."]
                });
            }

            return await _sender.Send(new UnpublishQuizCommand(request.DiplomaId, request.QuizId), ct);
        }, cancellationToken);
}
