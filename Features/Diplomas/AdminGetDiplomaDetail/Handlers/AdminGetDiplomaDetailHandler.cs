using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class AdminGetDiplomaDetailHandler : IRequestHandler<AdminGetDiplomaQuery, RequestResponse<DiplomaDto>>
{
    private readonly IDiplomaRepository _repository;
    public AdminGetDiplomaDetailHandler(IDiplomaRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<DiplomaDto>> Handle(AdminGetDiplomaQuery request, CancellationToken ct)
    {
        if (request.Id == Guid.Empty) return RequestResponse<DiplomaDto>.Failure(ErrorCode.DiplomaNotFound);
        var data = await _repository.GetAsync(request.Id, false, ct);
        return data is null ? RequestResponse<DiplomaDto>.Failure(ErrorCode.DiplomaNotFound) : RequestResponse<DiplomaDto>.Succeed(data);
    }
}
