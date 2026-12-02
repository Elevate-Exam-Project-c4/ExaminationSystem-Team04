using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas;

public sealed class BrowseDiplomasHandler : IRequestHandler<BrowseDiplomasQuery, RequestResponse<List<DiplomaDto>>>
{
    private readonly IDiplomaRepository _repository;
    public BrowseDiplomasHandler(IDiplomaRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<List<DiplomaDto>>> Handle(BrowseDiplomasQuery request, CancellationToken ct)
    {
        var data = await _repository.BrowseAsync(true, ct);
        return RequestResponse<List<DiplomaDto>>.Succeed(data);
    }
}
