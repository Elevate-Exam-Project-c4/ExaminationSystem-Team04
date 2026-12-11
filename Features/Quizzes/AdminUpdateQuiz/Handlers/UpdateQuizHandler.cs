using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Handlers;

public sealed class UpdateQuizHandler : IRequestHandler<UpdateQuizCommand, RequestResponse>
{
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateQuizHandler(IGenericRepository<Quiz, Guid> quizRepository, IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse> Handle(UpdateQuizCommand update, CancellationToken cancellationToken)
    {
        var quiz = await _quizRepository.GetAll()
            .FirstOrDefaultAsync(
                item => item.Id == update.QuizId && item.DiplomaId == update.DiplomaId &&
                    !item.IsDeleted && !item.Diploma.IsDeleted,
                cancellationToken);
        if (quiz is null)
        {
            return RequestResponse.Fail(404, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Quiz not found."]
            });
        }

        var newStart = update.StartDate.UtcDateTime;
        var newEnd = update.EndDate.UtcDateTime;
        var isLocked = await _quizRepository.GetAll()
            .IgnoreQueryFilters()
            .Where(item => item.Id == quiz.Id)
            .Select(item => item.QuizAttempts.Any())
            .SingleAsync(cancellationToken);

        var protectedSettingsChanged =
            update.DurationMinutes != quiz.DurationMintues ||
            update.PassScore != quiz.PassScore ||
            update.MaxAttempts != quiz.MaxAttempts ||
            newStart != quiz.StartDate ||
            newEnd != quiz.EndDate;

        var hasPublishedWindowClosed =
            (quiz.Status == QuizStatus.published || quiz.PublishedAt.HasValue) &&
            quiz.EndDate <= DateTime.UtcNow;
        if (hasPublishedWindowClosed && (newStart != quiz.StartDate || newEnd != quiz.EndDate))
        {
            return RequestResponse.Fail(409, new Dictionary<string, string[]>
            {
                ["Quiz.EntryClosed"] = ["A closed quiz cannot be rescheduled."]
            });
        }

        if (isLocked && protectedSettingsChanged)
        {
            return RequestResponse.Fail(409, new Dictionary<string, string[]>
            {
                ["Quiz.SettingsLocked"] = ["Assessment settings cannot change after the first attempt."]
            });
        }

        if (!isLocked)
        {
            quiz.StartDate = newStart;
            quiz.EndDate = newEnd;
            quiz.DurationMintues = update.DurationMinutes;
            quiz.PassScore = update.PassScore;
            quiz.MaxAttempts = update.MaxAttempts;
        }

        quiz.Title = update.Title.Trim();
        quiz.Instructions = string.IsNullOrWhiteSpace(update.Instructions) ? null : update.Instructions.Trim();
        quiz.UpdatedAt = DateTime.UtcNow;

        _quizRepository.Update(quiz);
        var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);
        return saved > 0
            ? RequestResponse.OK()
            : RequestResponse.Fail(400, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Failed to update quiz."]
            });
    }
}
