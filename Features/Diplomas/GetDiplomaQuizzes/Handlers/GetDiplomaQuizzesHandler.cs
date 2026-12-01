using System.Data;
using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.Diplomas;
public sealed class GetDiplomaQuizzesHandler : IRequestHandler<GetDiplomaQuizzesQuery, List<StudentQuizViewModel>?>
{
    private readonly AppDbContext _db;
    public GetDiplomaQuizzesHandler(AppDbContext db)
    {
        _db = db;
    }
    private IQueryable<Diploma> VisibleDiplomas()
    {
        return _db.Diplomas.AsNoTracking().Where(d => !d.IsDeleted &&
            _db.Quizzes.Any(q => q.DiplomaId == d.Id && !q.IsDeleted && q.Status == QuizStatus.published));
    }
    public async Task<List<StudentQuizViewModel>?> Handle(GetDiplomaQuizzesQuery request, CancellationToken ct)
    {
        if (!await VisibleDiplomas().AnyAsync(d => d.Id == request.Id, ct)) return null;
        return await _db.Quizzes.AsNoTracking()
            .Where(q => q.DiplomaId == request.Id && !q.IsDeleted && q.Status == QuizStatus.published &&
                _db.Diplomas.Any(d => d.Id == q.DiplomaId && !d.IsDeleted))
            .Select(q => new StudentQuizViewModel { Id = q.Id, Title = q.Title, Instructions = q.Instructions, StartDate = q.StartDate, EndDate = q.EndDate, DurationMinutes = q.DurationMintues, PassScore = q.PassScore, MaxAttempts = q.MaxAttempts }).ToListAsync(ct);
    }
}
