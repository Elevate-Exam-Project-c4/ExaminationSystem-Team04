using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.Shared.DTOs;
using exam_system.Features.Quizzes.Shared.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.Shared.Handlers;

public sealed class GetQuizLifecycleStateQueryHandler
    : IRequestHandler<GetQuizLifecycleStateQuery, RequestResponse<QuizLifecycleStateDto>>
{
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;

    public GetQuizLifecycleStateQueryHandler(IGenericRepository<Quiz, Guid> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<QuizLifecycleStateDto>> Handle(
        GetQuizLifecycleStateQuery request,
        CancellationToken cancellationToken)
    {
        var lifecycleState = await _quizRepository.GetAll()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(quiz => quiz.Id == request.QuizId && quiz.DiplomaId == request.DiplomaId &&
                !quiz.IsDeleted && !quiz.Diploma.IsDeleted)
            .Select(quiz => new QuizLifecycleStateDto(
                quiz.Status,
                quiz.QuizAttempts.Any(attempt =>
                    !attempt.IsDeleted && attempt.Status == QuizAttemptStatus.InProgress)))
            .FirstOrDefaultAsync(cancellationToken);

        return lifecycleState is null
            ? RequestResponse<QuizLifecycleStateDto>.Fail(404, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Quiz not found."]
            })
            : RequestResponse<QuizLifecycleStateDto>.OK(lifecycleState);
    }
}
