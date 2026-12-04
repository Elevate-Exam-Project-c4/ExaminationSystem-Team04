using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageQuestions.Common;
using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public class GetQuestionByIdOrchestrator
    {
        private readonly IGenericRepository<Question, Guid> _questionRepository;
        public GetQuestionByIdOrchestrator(IGenericRepository<Question, Guid> questionRepository)
        {
            _questionRepository = questionRepository;
        }
        public async Task<RequestResponse<QuestionDetailsDto>> GetQuestionByIdAsync(GetQuestionByIdQuery query)
        {
            // 1. Get question with its related data

            var question = await _questionRepository
                .GetQueryable()
                .Include(q => q.QuestionOptions)
                    .ThenInclude(qo => qo.Option)
                .Include(q => q.QuizQuestions)
                    .ThenInclude(qq => qq.Quiz)
                .FirstOrDefaultAsync(q =>
                    q.Id == query.Id &&
                    !q.IsDeleted);

            // 2. Check if question exists

            if (question == null)
            {
                return RequestResponse<QuestionDetailsDto>.Fail(404);
            }

            // 3. Get active quiz usages

            var quizUsages = question.QuizQuestions
                .Where(qq =>
                    !qq.IsDeleted &&
                    !qq.Quiz.IsDeleted)
                .Select(qq => new QuestionQuizUsageDto
                {
                    QuizId = qq.QuizId,
                    QuizTitle = qq.Quiz.Title,
                    QuizStatus = qq.Quiz.Status.ToString(),
                    OrderIndex = qq.OrderIndex
                })
                .ToList();

            // 4. Map question details

            var questionDetails = new QuestionDetailsDto
            {
                Id = question.Id,
                Text = question.Text,
                Explaination = question.Explaination,

                UsageCount = quizUsages.Count,

                IsConfigured =
                    QuestionReadiness.IsConfigured(question),

                QuizUsages = quizUsages
            };

            return RequestResponse<QuestionDetailsDto>
                .OK(questionDetails, 200);

        }
    }
}
