using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetTotalAttemptsQueryHandler
    : IRequestHandler<GetTotalAttemptsQuery, RequestResponse<int>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> _repository;

    public GetTotalAttemptsQueryHandler(IGenericRepository<QuizAttempt, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<int>> Handle(
        GetTotalAttemptsQuery request,
        CancellationToken cancellationToken)
    {
        var total = await _repository.GetAll()
            .AsNoTracking()
            .Where(attempt => !attempt.IsDeleted)
            .CountAsync(cancellationToken);

        return RequestResponse<int>.OK(total);
    }
}
