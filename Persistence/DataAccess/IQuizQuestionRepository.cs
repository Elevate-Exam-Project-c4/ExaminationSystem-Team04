using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;

namespace exam_system.Persistence.DataAccess;

public interface IQuizQuestionRepository
{
    Task<Quiz?> GetQuizForConfigurationAsync(Guid quizId, CancellationToken cancellationToken);

    Task<bool> HasAnyAttemptsAsync(Guid quizId, CancellationToken cancellationToken);

    Task<int> CountActiveQuestionsByIdsAsync(List<Guid> questionIds, CancellationToken cancellationToken);

    Task<List<QuizQuestion>> GetQuizQuestionLinksAsync(Guid quizId, CancellationToken cancellationToken);

    Task AddQuizQuestionLinksAsync(List<QuizQuestion> links, CancellationToken cancellationToken);

    Task<List<ConfigureQuizQuestionDto>> GetQuizQuestionMembershipAsync(Guid quizId, CancellationToken cancellationToken);
}