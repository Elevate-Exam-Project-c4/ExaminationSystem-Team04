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
public sealed class AdminDeleteDiplomaHandler : IRequestHandler<DeleteDiplomaCommand, EndpointResponse>
{
    private readonly AppDbContext _db;
    public AdminDeleteDiplomaHandler(AppDbContext db)
    {
        _db = db;
    }
    public async Task<EndpointResponse> Handle(DeleteDiplomaCommand request, CancellationToken ct)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var diploma = await _db.Diplomas.SingleOrDefaultAsync(d => d.Id == request.Id && !d.IsDeleted, ct);
        if (diploma is null) return EndpointResponse.Fail(404);
        if (await _db.Enrollments.AnyAsync(e => e.DiplomaId == request.Id && !e.IsDeleted, ct))
            return EndpointResponse.Fail(409, "The diploma has active enrollments.");
        diploma.IsDeleted = true;
        diploma.DeletedAt = diploma.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return EndpointResponse.OK(204);
    }
}
