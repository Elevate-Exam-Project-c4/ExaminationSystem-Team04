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
public sealed class AdminGetDiplomaDetailHandler : IRequestHandler<AdminGetDiplomaQuery, DiplomaDto?>
{
    private readonly AppDbContext _db;
    public AdminGetDiplomaDetailHandler(AppDbContext db)
    {
        _db = db;
    }
    public async Task<DiplomaDto?> Handle(AdminGetDiplomaQuery request, CancellationToken ct)
    {
        return await _db.Diplomas.AsNoTracking().Where(d => d.Id == request.Id && !d.IsDeleted)
            .Select(d => new DiplomaDto { Id = d.Id, Title = d.Title, Description = d.Description }).SingleOrDefaultAsync(ct);
    }
}
