using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class AdminBrowseDiplomasHandler : IRequestHandler<AdminBrowseDiplomasQuery, RequestResponse<List<DiplomaDto>>>
{
    private readonly IDiplomaRepository _repository;
    public AdminBrowseDiplomasHandler(IDiplomaRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<List<DiplomaDto>>> Handle(AdminBrowseDiplomasQuery request, CancellationToken ct)
    {
        var data = await _repository.BrowseAsync(false, ct);
        return RequestResponse<List<DiplomaDto>>.Succeed(data);
    }
}

