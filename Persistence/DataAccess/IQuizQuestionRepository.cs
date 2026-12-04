using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Persistence.DataAccess
{
    public interface IQuizQuestionRepository
    {
        Task<Quiz?> GetQuizForUpdateAsync(
            Guid quizId,
            CancellationToken cancellationToken);

        Task<bool> HasAnyAttemptsAsync(
            Guid quizId,
            CancellationToken cancellationToken);

        Task<List<Question>> GetActiveQuestionsByIdsAsync(
            List<Guid> questionIds,
            CancellationToken cancellationToken);

        Task<List<QuizQuestion>> GetActiveQuizQuestionsAsync(
            Guid quizId,
            CancellationToken cancellationToken);

        void UpdateQuizQuestions(
            IEnumerable<QuizQuestion> quizQuestions);

        void AddQuizQuestions(
            IEnumerable<QuizQuestion> quizQuestions);

        Task<List<QuizQuestion>> GetActiveQuizQuestionsWithDetailsAsync(
            Guid quizId,
            CancellationToken cancellationToken);
        Task<List<QuizQuestion>> GetAllQuizQuestionsAsync(
    Guid quizId,
    CancellationToken cancellationToken);
    }
}