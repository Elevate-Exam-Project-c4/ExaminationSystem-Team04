using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizWorkflowHandler : IRequestHandler<UnpublishQuizWorkflowCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UnpublishQuizWorkflowHandler(
        ISender sender,
        IGenericRepository<Quiz, Guid> quizRepository,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(
        UnpublishQuizWorkflowCommand request,
        CancellationToken cancellationToken) =>
        _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var eligibility = await _quizRepository.GetAll()
                .IgnoreQueryFilters()
                .Where(quiz => quiz.Id == request.QuizId && quiz.DiplomaId == request.DiplomaId &&
                    !quiz.IsDeleted && !quiz.Diploma.IsDeleted)
                .Select(quiz => new
                {
                    quiz.Status,
                    HasInProgressAttempts = quiz.QuizAttempts.Any(attempt =>
                        !attempt.IsDeleted && attempt.Status == QuizAttemptStatus.InProgress)
                })
                .FirstOrDefaultAsync(ct);

            if (eligibility is null)
            {
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Quiz not found."]
                });
            }

            if (eligibility.Status == QuizStatus.draft)
                return await _sender.Send(new UnpublishQuizCommand(request.DiplomaId, request.QuizId), ct);

            // TODO(EXAM-21/22): Run shared attempt reconciliation before checking active attempts.
            if (eligibility.HasInProgressAttempts)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.ActiveAttempts"] = ["Attempts must be finalized before unpublishing."]
                });
            }

            return await _sender.Send(new UnpublishQuizCommand(request.DiplomaId, request.QuizId), ct);
        }, cancellationToken);
}
