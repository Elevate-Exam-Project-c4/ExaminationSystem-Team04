using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared;
using exam_system.Features.Shared.QuizSettingsRequest;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Handlers
{
    public class UpdateQuizHandler : IRequestHandler<UpdateQuizCommand, QuizResult<QuizResponse>>
    {
        private readonly AppDbContext _dbcontext;
        public UpdateQuizHandler(AppDbContext dbcontext) => _dbcontext = dbcontext;

        public async Task<QuizResult<QuizResponse>> Handle(UpdateQuizCommand update, CancellationToken cancel )
        {

            if (!await _dbcontext.Diplomas.AnyAsync(d => d.Id == update.DiplomaId && !d.IsDeleted, cancel))
                return QuizResult<QuizResponse>.NotFound("Diploma not found.");

            var quiz = await _dbcontext.Quizzes.FirstOrDefaultAsync(
                q => q.Id == update.QuizId && q.DiplomaId == update.DiplomaId && !q.IsDeleted, cancel);
            if (quiz is null)
                return QuizResult<QuizResponse>.NotFound("Quiz not found.");

            var newStart = update.StartDate!.Value;
            var newEnd = update.EndDate!.Value;


            var isLocked = await _dbcontext.QuizAttempts
                .IgnoreQueryFilters()
                .AnyAsync(a => a.QuizId == quiz.Id, cancel);

            if (isLocked)
            {

                var changed = new List<string>();
                if (update.DurationMinutes != quiz.DurationMintues) changed.Add("DurationMinutes");
                if (update.PassScore != quiz.PassScore) changed.Add("PassScore");
                if (update.MaxAttempts != quiz.MaxAttempts) changed.Add("MaxAttempts");
                if(newStart != quiz.StartDate) changed.Add("StartDate");
                if(newEnd != quiz.EndDate) changed.Add("EndDate");

                
            }
            else
            {

                quiz.StartDate = newStart;
                quiz.EndDate = newEnd;
                quiz.DurationMintues = update.DurationMinutes;
                quiz.PassScore = update.PassScore;
                quiz.MaxAttempts = update.MaxAttempts;
            }

            quiz.Title = update.Title!.Trim();
            quiz.Instructions = string.IsNullOrWhiteSpace(update.Instructions) ? null : update.Instructions.Trim();
            quiz.UpdatedAt = DateTime.UtcNow;


            await _dbcontext.SaveChangesAsync(cancel);
            return QuizResult<QuizResponse>.Ok(QuizResponse.FromQuiz(quiz, isLocked));
        }
    }
}
