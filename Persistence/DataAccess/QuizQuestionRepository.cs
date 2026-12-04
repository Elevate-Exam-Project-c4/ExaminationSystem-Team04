using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess
{
    public class QuizQuestionRepository : IQuizQuestionRepository
    {
        private readonly AppDbContext _context;

        public QuizQuestionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Quiz?> GetQuizForUpdateAsync(
            Guid quizId,
            CancellationToken cancellationToken)
        {
            // Acquire an update lock on the Quiz row.
            // The lock is held until the transaction completes.

            return await _context.Quizzes
                // Use raw SQL to apply UPDLOCK and HOLDLOCK hints
                .FromSqlInterpolated($@"
                    SELECT *
                    FROM [Quizzes] WITH (UPDLOCK, HOLDLOCK)
                    WHERE [Id] = {quizId}
                      AND [IsDeleted] = 0")
                .SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> HasAnyAttemptsAsync(
            Guid quizId,
            CancellationToken cancellationToken)
        {
            return await _context.QuizAttempts
                .IgnoreQueryFilters()
                .AnyAsync(
                    x => x.QuizId == quizId,
                    cancellationToken);
        }

        public async Task<List<Question>> GetActiveQuestionsByIdsAsync(
            List<Guid> questionIds,
            CancellationToken cancellationToken)
        {
            if (questionIds.Count == 0)
                return new List<Question>();

            return await _context.Questions
                .IgnoreQueryFilters()
                .Where(x =>
                    questionIds.Contains(x.Id) &&
                    !x.IsDeleted)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<QuizQuestion>> GetActiveQuizQuestionsAsync(
            Guid quizId,
            CancellationToken cancellationToken)
        {
            return await _context.QuizQuestions
                .Where(x =>
                    x.QuizId == quizId &&
                    !x.IsDeleted)
                .ToListAsync(cancellationToken);
        }

        public void UpdateQuizQuestions(
            IEnumerable<QuizQuestion> quizQuestions)
        {
            _context.QuizQuestions.UpdateRange(quizQuestions);
        }

        public void AddQuizQuestions(
            IEnumerable<QuizQuestion> quizQuestions)
        {
            _context.QuizQuestions.AddRange(quizQuestions);
        }

        public async Task<List<QuizQuestion>>
            GetActiveQuizQuestionsWithDetailsAsync(
                Guid quizId,
                CancellationToken cancellationToken)
        {
            return await _context.QuizQuestions
                .AsNoTracking()
                .Where(x =>
                    x.QuizId == quizId &&
                    !x.IsDeleted)
                .Include(x => x.Question)
                    .ThenInclude(x => x.QuestionOptions)
                .OrderBy(x => x.OrderIndex)
                .ToListAsync(cancellationToken);
        }
        public async Task<List<QuizQuestion>> GetAllQuizQuestionsAsync(
    Guid quizId,
    CancellationToken cancellationToken)
        {
            return await _context.QuizQuestions
                .IgnoreQueryFilters()
                .Where(x => x.QuizId == quizId)
                .ToListAsync(cancellationToken);
        }
    }
}