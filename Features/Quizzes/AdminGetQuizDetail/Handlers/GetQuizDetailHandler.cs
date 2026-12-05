using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.QuizSettingsRequest;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Handlers
{
    public class GetQuizDetailHandler : IRequestHandler<GetQuizDetailQuery, QuizResult<QuizResponse>>
    {
        private readonly AppDbContext _dbContext;
        public GetQuizDetailHandler(AppDbContext dbcontext) => _dbContext = dbcontext;

        public async Task<QuizResult<QuizResponse>> Handle(GetQuizDetailQuery query, CancellationToken cancel)
        {
            if (!await _dbContext.Diplomas.AnyAsync(d => d.Id == query.DiplomaId && !d.IsDeleted, cancel))
                return QuizResult<QuizResponse>.NotFound("Diploma not found.");

            var quiz = await _dbContext.Quizzes.AsNoTracking().FirstOrDefaultAsync(
                x => x.Id == query.QuizId && x.DiplomaId == query.DiplomaId && !x.IsDeleted, cancel);
            if (quiz is null)
                return QuizResult<QuizResponse>.NotFound("Quiz not found.");

            var isLocked = await _dbContext.QuizAttempts.IgnoreQueryFilters().AnyAsync(a => a.QuizId == quiz.Id, cancel);
            return QuizResult<QuizResponse>.Ok(QuizResponse.FromQuiz(quiz, isLocked));
        }
    }
}
