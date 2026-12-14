using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetTotalQuizzesQueryHandler
    : IRequestHandler<GetTotalQuizzesQuery, RequestResponse<int>>
{
    private readonly IGenericRepository<Quiz, Guid> _repository;

    public GetTotalQuizzesQueryHandler(IGenericRepository<Quiz, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<int>> Handle(
        GetTotalQuizzesQuery request,
        CancellationToken cancellationToken)
    {
        var total = await _repository.GetAll()
            .AsNoTracking()
            .Where(quiz => !quiz.IsDeleted)
            .CountAsync(cancellationToken);

        return RequestResponse<int>.OK(total);
    }
}
