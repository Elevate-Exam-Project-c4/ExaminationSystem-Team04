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
public sealed class GetAllDiplomasHandler : IRequestHandler<GetAllDiplomasQuery, List<DiplomaViewModel>>
{
    private readonly AppDbContext _db;
    public GetAllDiplomasHandler(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<DiplomaViewModel>> Handle(GetAllDiplomasQuery request, CancellationToken ct)
    {
        return await _db.Diplomas.AsNoTracking().Where(d => !d.IsDeleted).OrderBy(d => d.Title)
            .Select(d => new DiplomaViewModel { Id = d.Id, Title = d.Title, Description = d.Description }).ToListAsync(ct);
    }
}
