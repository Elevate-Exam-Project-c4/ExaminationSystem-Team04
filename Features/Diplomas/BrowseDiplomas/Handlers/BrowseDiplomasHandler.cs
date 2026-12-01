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
public sealed class BrowseDiplomasHandler : IRequestHandler<BrowseDiplomasQuery, List<DiplomaViewModel>>
{
    private readonly AppDbContext _db;
    public BrowseDiplomasHandler(AppDbContext db)
    {
        _db = db;
    }
    private IQueryable<Diploma> VisibleDiplomas()
    {
        return _db.Diplomas.AsNoTracking().Where(d => !d.IsDeleted &&
            _db.Quizzes.Any(q => q.DiplomaId == d.Id && !q.IsDeleted && q.Status == QuizStatus.published));
    }
    public async Task<List<DiplomaViewModel>> Handle(BrowseDiplomasQuery request, CancellationToken ct)
    {
        return await VisibleDiplomas().OrderBy(d => d.Title)
            .Select(d => new DiplomaViewModel { Id = d.Id, Title = d.Title, Description = d.Description }).ToListAsync(ct);
    }
}
