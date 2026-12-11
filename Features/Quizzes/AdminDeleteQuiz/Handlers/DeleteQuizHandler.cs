using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers;

public sealed class DeleteQuizHandler : IRequestHandler<DeleteQuizCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteQuizHandler(
        ISender sender,
        IGenericRepository<Quiz, Guid> quizRepository,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(DeleteQuizCommand request, CancellationToken cancellationToken) =>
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

            if (eligibility.Status == QuizStatus.published)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.Published"] = ["Unpublish the quiz before deleting it."]
                });
            }

            // TODO(EXAM-21/22): Run shared attempt reconciliation before checking active attempts.
            if (eligibility.HasInProgressAttempts)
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
