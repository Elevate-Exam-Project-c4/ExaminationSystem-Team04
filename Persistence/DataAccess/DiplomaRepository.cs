using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess;

public sealed class DiplomaRepository : GenericRepository<Diploma, Guid>, IDiplomaRepository
{
    private readonly AppDbContext _db;

    public DiplomaRepository(AppDbContext db) : base(db)
    {
        _db = db;
    }

    private IQueryable<Diploma> Active(bool studentOnly)
    {
        return _db.Diplomas.AsNoTracking()
            .Where(d => !d.IsDeleted && (!studentOnly || _db.Quizzes.Any(q =>
                q.DiplomaId == d.Id && !q.IsDeleted && q.Status == QuizStatus.published)));
    }

    public Task<Diploma?> GetActiveForUpdateAsync(Guid id, CancellationToken ct)
    {
        return _db.Diplomas.SingleOrDefaultAsync(d => d.Id == id && !d.IsDeleted, ct);
    }

    public Task<bool> HasActiveEnrollmentsAsync(Guid id, CancellationToken ct)
    {
        return _db.Enrollments.AnyAsync(e => e.DiplomaId == id && !e.IsDeleted, ct);
    }

    public Task<int> UpdateDetailsAsync(Diploma diploma, CancellationToken ct)
    {
        return _db.Diplomas.Where(d => d.Id == diploma.Id && !d.IsDeleted)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.Title, diploma.Title)
                .SetProperty(d => d.Description, diploma.Description)
                .SetProperty(d => d.UpdatedAt, diploma.UpdatedAt), ct);
    }

    public Task<List<DiplomaDto>> BrowseAsync(bool studentVisibleOnly, CancellationToken ct)
    {
        return Active(studentVisibleOnly).OrderBy(d => d.Title)
            .Select(d => new DiplomaDto { Id = d.Id, Title = d.Title, Description = d.Description }).ToListAsync(ct);
    }

    public async Task<PaginatedResult<StudentDiplomaDto>> StudentBrowseAsync(Guid StudentID, int pageNumber, int pageSize, CancellationToken ct)
    {
        {
            var query = Active(true);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(d => d.Title)
                .ThenBy(d => d.Id)
                .Skip(checked((pageNumber - 1) * pageSize))
                .Take(pageSize)
                .Select(d => new StudentDiplomaDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description,

                    IsEnrolled = _db.Enrollments.Any(e =>
                        e.DiplomaId == d.Id &&
                        e.StudentId == StudentID &&
                        !e.IsDeleted),

                    PublishedQuizCount = _db.Quizzes.Count(q =>
                        q.DiplomaId == d.Id &&
                        !q.IsDeleted &&
                        q.Status == QuizStatus.published),

                    AttemptedQuizCount = _db.Quizzes.Count(q =>
                        q.DiplomaId == d.Id &&
                        !q.IsDeleted &&
                        q.Status == QuizStatus.published &&
                        _db.QuizAttempts.Any(a =>
                            a.QuizId == q.Id &&
                            a.StudentId == StudentID &&
                            !a.IsDeleted &&
                            (a.Status == QuizAttemptStatus.Submitted || a.Status == QuizAttemptStatus.TimeOut))),

                    PassedQuizCount = _db.Quizzes.Count(q =>
                        q.DiplomaId == d.Id &&
                        !q.IsDeleted &&
                        q.Status == QuizStatus.published &&
                        _db.QuizAttempts.Any(a =>
                            a.QuizId == q.Id &&
                            a.StudentId == StudentID &&
                            !a.IsDeleted &&
                            (a.Status == QuizAttemptStatus.Submitted || a.Status == QuizAttemptStatus.TimeOut) &&
                            a.IsPassed))
                })
                .ToListAsync(ct);

            foreach (var item in items)
            {
                item.IsCompleted =
                    item.PublishedQuizCount > 0 &&
                    item.PassedQuizCount == item.PublishedQuizCount;
            }

            return new PaginatedResult<StudentDiplomaDto>
            {
                Items = items,
                TotalCount = total,
                PageIndex = pageNumber,
                PageSize = pageSize
            };
        }
    }

    public Task<DiplomaDto?> GetAsync(Guid id, bool studentVisibleOnly, CancellationToken ct)
    {
        return Active(studentVisibleOnly).Where(d => d.Id == id)
            .Select(d => new DiplomaDto { Id = d.Id, Title = d.Title, Description = d.Description }).SingleOrDefaultAsync(ct);
    }

    public Task<bool> IsVisibleToStudentsAsync(Guid id, CancellationToken ct)
    {
        return Active(true).AnyAsync(d => d.Id == id, ct);
    }

    public Task<List<Guid>> GetExpiredAttemptsAsync(Guid diplomaId, Guid studentId, DateTime now, CancellationToken ct)
    {
        return _db.QuizAttempts.AsNoTracking().Where(a => !a.IsDeleted && a.Status == QuizAttemptStatus.InProgress &&
            a.AttemptDeadline <= now && (a.StudentId == studentId ||
                (a.Quiz.DiplomaId == diplomaId && !a.Quiz.IsDeleted && a.Quiz.Status == QuizStatus.published)))
            .Select(a => a.Id).ToListAsync(ct);
    }

    public Task<Guid?> GetStudentActiveQuizAsync(Guid studentId, DateTime now, CancellationToken ct)
    {
        return _db.QuizAttempts.AsNoTracking().Where(a => !a.IsDeleted && a.StudentId == studentId &&
            a.Status == QuizAttemptStatus.InProgress && a.AttemptDeadline > now)
            .Select(a => (Guid?)a.QuizId).FirstOrDefaultAsync(ct);
    }

    public Task<List<StudentQuizDto>> GetPublishedQuizzesAsync(Guid id, Guid studentId, DateTime now, CancellationToken ct)
    {
        return _db.Quizzes.AsNoTracking().Where(q => q.DiplomaId == id && !q.IsDeleted && q.Status == QuizStatus.published &&
                _db.Diplomas.Any(d => d.Id == q.DiplomaId && !d.IsDeleted))
            .Select(q => new StudentQuizDto { Id = q.Id, Title = q.Title, Instructions = q.Instructions,
                StartDate = q.StartDate, EndDate = q.EndDate, DurationMinutes = q.DurationMintues,
                PassScore = q.PassScore, MaxAttempts = q.MaxAttempts,
                TotalQuestionCount = q.QuizQuestions.Count(qq => !qq.IsDeleted && !qq.Question.IsDeleted),
                IsEnrolled = _db.Enrollments.Any(e => e.DiplomaId == id && e.StudentId == studentId && !e.IsDeleted),
                FinalizedAttempts = q.QuizAttempts.Count(a => !a.IsDeleted && a.StudentId == studentId &&
                    (a.Status == QuizAttemptStatus.Submitted || a.Status == QuizAttemptStatus.TimeOut)),
                BestFinalizedScore = q.QuizAttempts.Where(a => !a.IsDeleted && a.StudentId == studentId &&
                    (a.Status == QuizAttemptStatus.Submitted || a.Status == QuizAttemptStatus.TimeOut))
                    .Max(a => (decimal?)a.AttemptScore),
                HasActiveAttempts = q.QuizAttempts.Any(a => !a.IsDeleted && a.Status == QuizAttemptStatus.InProgress && a.AttemptDeadline > now)
            }).ToListAsync(ct);
    }
}
