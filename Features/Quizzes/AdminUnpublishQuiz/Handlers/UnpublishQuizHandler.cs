using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.Queries;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizHandler : IRequestHandler<UnpublishQuizCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UnpublishQuizHandler(
        ISender sender,
        IGenericRepository<Quiz, Guid> quizRepository,
        IGenericRepository<QuizAttempt, Guid> attemptRepository,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _quizRepository = quizRepository;
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(UnpublishQuizCommand request, CancellationToken cancellationToken) =>
        _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var diplomaExists = await _sender.Send(new GetActiveDiplomaQuery(request.DiplomaId), ct);
            if (!diplomaExists)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["Diploma"] = ["Diploma not found."]
                });

            var quiz = await _quizRepository.GetAll()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(item => item.Id == request.QuizId &&
                    item.DiplomaId == request.DiplomaId && !item.IsDeleted && !item.Diploma.IsDeleted, ct);
            if (quiz is null)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Quiz not found."]
                });

            if (quiz.Status == QuizStatus.draft)
                return RequestResponse.OK();

            var now = DateTime.UtcNow;
            var expiredAttempts = await _attemptRepository.GetAll()
                .IgnoreQueryFilters()
                .Where(attempt => attempt.QuizId == quiz.Id && !attempt.IsDeleted &&
                    attempt.Status == QuizAttemptStatus.InProgress && attempt.AttemptDeadline <= now)
                .ToListAsync(ct);

            foreach (var attempt in expiredAttempts)
            {
                attempt.Status = QuizAttemptStatus.TimeOut;
                attempt.SubmittedAt = attempt.AttemptDeadline;
                attempt.UpdatedAt = now;
                _attemptRepository.Update(attempt);
            }

            if (expiredAttempts.Count > 0)
                await _unitOfWork.SaveChangesAsync(ct);

            var hasActiveAttempt = await _attemptRepository.GetAll()
                .IgnoreQueryFilters()
                .AnyAsync(attempt => attempt.QuizId == quiz.Id && !attempt.IsDeleted &&
                    attempt.Status == QuizAttemptStatus.InProgress && attempt.AttemptDeadline > now, ct);

            if (hasActiveAttempt)
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.ActiveAttempts"] = ["The quiz cannot be unpublished while a student attempt is in progress."]
                });

            quiz.Status = QuizStatus.draft;
            quiz.UpdatedAt = now;
            _quizRepository.Update(quiz);

            var saved = await _unitOfWork.SaveChangesAsync(ct);
            return saved > 0
                ? RequestResponse.OK()
                : RequestResponse.Fail(400, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Failed to unpublish quiz."]
                });
        }, cancellationToken);
}
