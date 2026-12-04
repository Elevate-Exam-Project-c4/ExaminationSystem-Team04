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
        if (request.PageNumber < 1 || request.PageSize < 1 || request.PageSize > 100 ||
            ((long)request.PageNumber - 1) * request.PageSize > int.MaxValue)
        {
            return RequestResponse<PaginatedResult<StudentDiplomaDto>>.Failure(
                ErrorCode.ValidationError,
                new Dictionary<string, string[]> { ["Pagination"] = ["Invalid page number or page size."] });
        }

        var data = await _repository.StudentBrowseAsync(request.StudentId, request.PageNumber, request.PageSize, ct);
        return RequestResponse<PaginatedResult<StudentDiplomaDto>>.Succeed(data);
    }
}
