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
public sealed class UpdateDiplomaHandler : IRequestHandler<UpdateDiplomaCommand, EndpointResponse<DiplomaViewModel>>
{
    private readonly AppDbContext _db;
    public UpdateDiplomaHandler(AppDbContext db)
    {
        _db = db;
    }
    public async Task<EndpointResponse<DiplomaViewModel>> Handle(UpdateDiplomaCommand request, CancellationToken ct)
    {
        var diploma = await _db.Diplomas.SingleOrDefaultAsync(d => d.Id == request.Id && !d.IsDeleted, ct);
        if (diploma is null) return EndpointResponse<DiplomaViewModel>.Fail(404);
        diploma.Title = request.Data.Title!;
        diploma.Description = request.Data.Description;
        diploma.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return EndpointResponse<DiplomaViewModel>.OK(new DiplomaViewModel { Id = diploma.Id, Title = diploma.Title, Description = diploma.Description });
    }
}
