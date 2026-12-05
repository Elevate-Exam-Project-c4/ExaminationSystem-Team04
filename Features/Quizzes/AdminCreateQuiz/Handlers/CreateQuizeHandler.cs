using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.QuizSettingsRequest;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using exam_system.Features.Quizzes;

using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers
{
    public class CreateQuizeHandler
    {
        public class CreateQuizHandler : IRequestHandler<CreateQuizCommand, QuizResult<QuizResponse>>
        {
            private readonly AppDbContext _dbcontext;
            public CreateQuizHandler(AppDbContext dbcontext) => _dbcontext = dbcontext;

            public async Task<QuizResult<QuizResponse>> Handle(CreateQuizCommand create, CancellationToken cancel)
            {

                var diplomaExists = await _dbcontext.Diplomas.AnyAsync(d => d.Id == create.DiplomaId && !d.IsDeleted, cancel);
                if (!diplomaExists)
                    return QuizResult<QuizResponse>.NotFound("Diploma not found.");

                var date = DateTime.UtcNow;
                var quiz = new Quiz
                {
                    Id = Guid.NewGuid(),
                    DiplomaId = create.DiplomaId,
                    Title = create.Title!.Trim(),
                    Instructions = string.IsNullOrWhiteSpace(create.Instructions) ? null : create.Instructions.Trim(),
                    StartDate = create.StartDate!.Value,
                    EndDate = create.EndDate!.Value,
                    DurationMintues = create.DurationMinutes,
                    PassScore = create.PassScore,
                    MaxAttempts = create.MaxAttempts,
                    Status = QuizStatus.draft,
                    CreatedAt = date,
                    UpdatedAt = date
                };


                _dbcontext.Quizzes.Add(quiz);
                await _dbcontext.SaveChangesAsync(cancel);

                return QuizResult<QuizResponse>.Ok(QuizResponse.FromQuiz(quiz, isLocked: false));
            }
        }
    }
}

    

