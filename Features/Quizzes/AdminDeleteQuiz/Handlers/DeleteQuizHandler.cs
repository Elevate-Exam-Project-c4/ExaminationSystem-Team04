using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.Queries;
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
    private readonly IGenericRepository<QuizQuestion, Guid> _membershipRepository;
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteQuizHandler(
        ISender sender,
        IGenericRepository<Quiz, Guid> quizRepository,
        IGenericRepository<QuizQuestion, Guid> membershipRepository,
        IGenericRepository<QuizAttempt, Guid> attemptRepository,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _quizRepository = quizRepository;
        _membershipRepository = membershipRepository;
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(DeleteQuizCommand request, CancellationToken cancellationToken) =>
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

            if (quiz.Status == QuizStatus.published)
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.Published"] = ["Unpublish the quiz before deleting it."]
                });

            var now = DateTime.UtcNow;
            var hasActiveAttempt = await _attemptRepository.GetAll()
                .IgnoreQueryFilters()
                .AnyAsync(attempt => attempt.QuizId == quiz.Id && !attempt.IsDeleted &&
                    attempt.Status == QuizAttemptStatus.InProgress && attempt.AttemptDeadline > now, ct);
            if (hasActiveAttempt)
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.ActiveAttempts"] = ["The quiz cannot be deleted while a student attempt is in progress."]
                });

            var memberships = await _membershipRepository.GetAll()
                .IgnoreQueryFilters()
                .Where(membership => membership.QuizId == quiz.Id && !membership.IsDeleted)
                .ToListAsync(ct);

            foreach (var membership in memberships)
                _membershipRepository.SoftDelete(membership);

            _quizRepository.SoftDelete(quiz);
            var saved = await _unitOfWork.SaveChangesAsync(ct);
            return saved > 0
                ? RequestResponse.OK()
                : RequestResponse.Fail(400, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Failed to delete quiz."]
                });
        }, cancellationToken);
}
