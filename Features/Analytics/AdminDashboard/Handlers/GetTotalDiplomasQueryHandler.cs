using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetTotalDiplomasQueryHandler
    : IRequestHandler<GetTotalDiplomasQuery, RequestResponse<int>>
{
    private readonly IGenericRepository<Diploma, Guid> _repository;

    public GetTotalDiplomasQueryHandler(IGenericRepository<Diploma, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<int>> Handle(
        GetTotalDiplomasQuery request,
        CancellationToken cancellationToken)
    {
        var total = await _repository.GetAll()
            .AsNoTracking()
            .Where(diploma => !diploma.IsDeleted)
            .CountAsync(cancellationToken);

        return RequestResponse<int>.OK(total);
    }
}
