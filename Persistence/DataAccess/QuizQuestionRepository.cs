using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess;

public class QuizQuestionRepository(AppDbContext context) : IQuizQuestionRepository
{
    public async Task<Quiz?> GetQuizForConfigurationAsync(
        Guid quizId,
        CancellationToken cancellationToken)
    {
        return await context.Quizzes
            .FromSqlInterpolated(
                $"SELECT * FROM [Quizzes] WITH (UPDLOCK, ROWLOCK) WHERE [Id] = {quizId} AND [IsDeleted] = 0")
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> HasAnyAttemptsAsync(
        Guid quizId,
        CancellationToken cancellationToken)
    {
        return await context.QuizAttempts
            .AnyAsync(attempt => attempt.QuizId == quizId, cancellationToken);
    }

    public async Task<int> CountActiveQuestionsByIdsAsync(
        List<Guid> questionIds,
        CancellationToken cancellationToken)
    {
        return await context.Questions
            .AsNoTracking()
            .CountAsync(
                question => questionIds.Contains(question.Id) && !question.IsDeleted,
                cancellationToken);
    }

    public async Task<List<QuizQuestion>> GetQuizQuestionLinksAsync(
        Guid quizId,
        CancellationToken cancellationToken)
    {
        return await context.QuizQuestions
            .Where(link => link.QuizId == quizId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddQuizQuestionLinksAsync(
        List<QuizQuestion> links,
        CancellationToken cancellationToken)
    {
        await context.QuizQuestions.AddRangeAsync(links, cancellationToken);
    }

    public async Task<List<ConfigureQuizQuestionDto>> GetQuizQuestionMembershipAsync(
        Guid quizId,
        CancellationToken cancellationToken)
    {
        return await context.QuizQuestions
            .AsNoTracking()
            .Where(link => link.QuizId == quizId && !link.IsDeleted)
            .OrderBy(link => link.OrderIndex)
            .Select(link => new ConfigureQuizQuestionDto
            {
                QuestionId = link.QuestionId,
                OrderIndex = link.OrderIndex
            })
            .ToListAsync(cancellationToken);
    }
}