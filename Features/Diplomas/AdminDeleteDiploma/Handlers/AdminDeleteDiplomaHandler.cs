using System.Data;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas;

public sealed class AdminDeleteDiplomaHandler : IRequestHandler<DeleteDiplomaCommand, RequestResponse<bool>>
{
    private readonly IDiplomaRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public AdminDeleteDiplomaHandler(IDiplomaRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<bool>> Handle(DeleteDiplomaCommand request, CancellationToken ct)
    {
        if (request.Id == Guid.Empty) return RequestResponse<bool>.Failure(ErrorCode.DiplomaNotFound);
        await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var diploma = await _repository.GetActiveForUpdateAsync(request.Id, ct);
        if (diploma is null) return RequestResponse<bool>.Failure(ErrorCode.DiplomaNotFound);
        if (await _repository.HasActiveEnrollmentsAsync(request.Id, ct))
            return RequestResponse<bool>.Failure(ErrorCode.DiplomaHasActiveEnrollments);
        diploma.IsDeleted = true;
        diploma.DeletedAt = diploma.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return RequestResponse<bool>.Succeed(true);
    }
}
