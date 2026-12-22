using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.AdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.AdminDashboard.Handlers;

public sealed class GetOverallPassRateQueryHandler
    : IRequestHandler<GetOverallPassRateQuery, RequestResponse<decimal>>
{
    private readonly IGenericRepository<QuizAttempt, Guid> _repository;

    public GetOverallPassRateQueryHandler(IGenericRepository<QuizAttempt, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<decimal>> Handle(
        GetOverallPassRateQuery request,
        CancellationToken cancellationToken)
    {
        var completedAttempts = _repository.GetAll()
            .AsNoTracking()
            .Where(attempt => !attempt.IsDeleted &&
                (attempt.Status == QuizAttemptStatus.Submitted ||
                 attempt.Status == QuizAttemptStatus.TimeOut));

        var completed = await completedAttempts.CountAsync(cancellationToken);
        if (completed == 0)
            return RequestResponse<decimal>.OK(0m);

        var passed = await completedAttempts
            .Where(attempt => attempt.IsPassed)
            .CountAsync(cancellationToken);

        var passRate = passed * 100m / completed;
        return RequestResponse<decimal>.OK(passRate);
    }
}
