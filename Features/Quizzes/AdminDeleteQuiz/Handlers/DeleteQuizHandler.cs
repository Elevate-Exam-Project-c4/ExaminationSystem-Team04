using exam_system.Common.Enums;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Quizzes.Shared.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers;

public sealed class DeleteQuizHandler : IRequestHandler<DeleteQuizCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteQuizHandler(ISender sender, IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(DeleteQuizCommand request, CancellationToken cancellationToken) =>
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
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.Published"] = ["Unpublish the quiz before deleting it."]
                });
            }

            if (lifecycleResponse.Data.HasInProgressAttempts)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.ActiveAttempts"] = ["Attempts must be finalized before deleting."]
                });
            }

            var detached = await _sender.Send(
                new DetachQuizQuestionsCommand(request.DiplomaId, request.QuizId), ct);
            if (!detached.Success)
                return detached;

            return await _sender.Send(new RetireQuizCommand(request.DiplomaId, request.QuizId), ct);
        }, cancellationToken);
}
