using System.Data;
using exam_system.Domain.Entities.Enrollments;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.EnrollDiploma.Handlers;

public sealed class EnrollDiplomaHandler : IRequestHandler<EnrollDiplomaCommand, RequestResponse<int>>
{
    private readonly IDiplomaRepository _diplomas;
    private readonly IGenericRepository<Enrollment, int> _enrollments;
    private readonly IUnitOfWork _unitOfWork;

    public EnrollDiplomaHandler(IDiplomaRepository diplomas, IGenericRepository<Enrollment, int> enrollments, IUnitOfWork unitOfWork)
    {
        _diplomas = diplomas;
        _enrollments = enrollments;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<int>> Handle(EnrollDiplomaCommand request, CancellationToken ct)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        if (!await _diplomas.IsVisibleToStudentsAsync(request.DiplomaId, ct))
            return RequestResponse<int>.Failure(ErrorCode.DiplomaNotFound);

        var exists = await _enrollments.GetAll().AnyAsync(e =>
            e.StudentId == request.StudentId && e.DiplomaId == request.DiplomaId, ct);
        if (exists)
            return RequestResponse<int>.Failure(ErrorCode.AlreadyEnrolled);

        var now = DateTime.UtcNow;
        var enrollment = new Enrollment
        {
            StudentId = request.StudentId,
            DiplomaId = request.DiplomaId,
            EnrolledAt = now,
            CreatedAt = now,
            UpdatedAt = now
        };
        await _enrollments.AddAsync(enrollment, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return RequestResponse<int>.Succeed(enrollment.Id);
    }
}
