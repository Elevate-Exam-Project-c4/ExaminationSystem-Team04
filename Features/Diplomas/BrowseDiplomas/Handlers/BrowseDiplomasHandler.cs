using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class BrowseDiplomasHandler : IRequestHandler<BrowseDiplomasQuery, RequestResponse<PaginatedResult<StudentDiplomaDto>>>
{
    private readonly IDiplomaRepository _repository;
    public BrowseDiplomasHandler(IDiplomaRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<PaginatedResult<StudentDiplomaDto>>> Handle(BrowseDiplomasQuery request, CancellationToken ct)
    {
        var data = await _repository.StudentBrowseAsync(request.StudentId, request.PageNumber, request.PageSize, ct);
        return RequestResponse<PaginatedResult<StudentDiplomaDto>>.Succeed(data);
    }
}
