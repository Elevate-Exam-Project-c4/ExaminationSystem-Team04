using exam_system.Common.Enums;
using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public class UpdateQuestionOrchestrator
    {
        private readonly IGenericRepository<Question, Guid> _questionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateQuestionOrchestrator(
            IGenericRepository<Question, Guid> questionRepository,
            IUnitOfWork unitOfWork)
        {
            _questionRepository = questionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<Guid>> UpdateQuestionAsync(
            UpdateQuestionCommand command)
        {
            // 1. Get the Question with its related Quizzes and Attempts

            var question = await _questionRepository
                .GetQueryable()
                .Include(q => q.QuizQuestions)
                    .ThenInclude(qq => qq.Quiz)
                        .ThenInclude(quiz => quiz.QuizAttempts)
                .FirstOrDefaultAsync(q =>
                    q.Id == command.Id &&
                    !q.IsDeleted);

            // 2. Check if Question exists

            if (question == null)
            {
                return RequestResponse<Guid>.Fail(404);
            }

            // 3. Check if Question is locked

            var isLocked = question.QuizQuestions.Any(qq =>
                !qq.IsDeleted &&
                !qq.Quiz.IsDeleted &&
                (
                    qq.Quiz.Status == QuizStatus.published ||
                    qq.Quiz.QuizAttempts.Any()
                ));

            if (isLocked)
            {
                return RequestResponse<Guid>.Fail(409);
            }

            // 4. Update Question content

            question.Text = command.Text;
            question.Explaination = command.Explaination;


            _questionRepository.Update(question);

            await _unitOfWork.SaveChangesAsync();


            return RequestResponse<Guid>.OK(question.Id, 200);
        }
    }
}
    

