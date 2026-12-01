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
public sealed class CreateDiplomaHandler : IRequestHandler<CreateDiplomaCommand, EndpointResponse<DiplomaViewModel>>
{
    private readonly AppDbContext _db;
    public CreateDiplomaHandler(AppDbContext db)
    {
        _db = db;
    }
    public async Task<EndpointResponse<DiplomaViewModel>> Handle(CreateDiplomaCommand request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var diploma = new Diploma { Id = Guid.NewGuid(), Title = request.Data.Title!, Description = request.Data.Description, CreatedAt = now, UpdatedAt = now };
        _db.Diplomas.Add(diploma);
        await _db.SaveChangesAsync(ct);
        return EndpointResponse<DiplomaViewModel>.OK(new DiplomaViewModel { Id = diploma.Id, Title = diploma.Title, Description = diploma.Description }, 201);
    }
}
