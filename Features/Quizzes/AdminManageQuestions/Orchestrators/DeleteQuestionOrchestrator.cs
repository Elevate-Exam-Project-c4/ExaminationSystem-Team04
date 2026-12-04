using exam_system.Common.Enums;
using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public class DeleteQuestionOrchestrator
    {
        private readonly IGenericRepository<Question, Guid> _questionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteQuestionOrchestrator(IGenericRepository<Question, Guid> questionRepository, IUnitOfWork unitOfWork)
        {
            _questionRepository = questionRepository;
            _unitOfWork = unitOfWork;
        }
        // checking the question and it's relations to quizes and attempts before deleting it
        public async Task<RequestResponse> DeleteQuestionAsync(
              DeleteQuestionCommand command)
        {
            // 1. Get the Question with its related data
            var question = await _questionRepository
                .GetQueryable()
                .Include(q => q.QuizQuestions)
                    .ThenInclude(qq => qq.Quiz)
                        .ThenInclude(q => q.QuizAttempts)
                .Include(q => q.QuestionOptions)
                .FirstOrDefaultAsync(q =>
                    q.Id == command.Id && !q.IsDeleted);
            //question not found
            if (question == null)
            {
                return RequestResponse.Fail(404);
            }
            //is it locked? if the question is part of a published quiz or has attempts, it cannot be deleted
            var isLocked = question.QuizQuestions.Any(qq =>
             !qq.IsDeleted &&
            !qq.Quiz.IsDeleted &&
    (
        qq.Quiz.Status == QuizStatus.published ||
        qq.Quiz.QuizAttempts.Any()
    ));
            if (isLocked)
            {
                return RequestResponse.Fail(409);
            }
            // 2. Soft delete 
            var deletedAt = DateTime.UtcNow;

            question.IsDeleted = true;
            question.DeletedAt = deletedAt;
            foreach (var quizQuestion in question.QuizQuestions)
            {
                if (!quizQuestion.IsDeleted)
                {
                    quizQuestion.IsDeleted = true;
                    quizQuestion.DeletedAt = deletedAt;
                }
            }
            foreach (var questionOption in question.QuestionOptions)
            {
                if (!questionOption.IsDeleted)
                {
                    questionOption.IsDeleted = true;
                    questionOption.DeletedAt = deletedAt;
                }
            }
            await _unitOfWork.SaveChangesAsync();

            return RequestResponse.OK(200);
        }
    }
}
