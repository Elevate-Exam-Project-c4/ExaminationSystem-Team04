using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageQuestions.Common;
using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public class GetQuestionsOrchestrator
    {
        private readonly IGenericRepository<Question, Guid> _questionRepository;

        public GetQuestionsOrchestrator(
            IGenericRepository<Question, Guid> questionRepository)
        {
            _questionRepository = questionRepository;
        }

        public async Task<RequestResponse<PaginatedResult<QuestionListDto>>> GetQuestionsAsync(
            GetQuestionsQuery request)
        {
            // 1. Get active questions with their options and quiz usage

            var questions = await _questionRepository
                .GetQueryable()
                .Where(q => !q.IsDeleted)
                .Include(q => q.QuestionOptions)
                    .ThenInclude(qo => qo.Option)
                .Include(q => q.QuizQuestions)
                    .ThenInclude(qq => qq.Quiz)
                .ToListAsync();

            // 2. Search by question text

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                questions = questions
                    .Where(q => q.Text.Contains(
                        request.SearchTerm,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // 3. Get total count before pagination

            var totalCount = questions.Count;

            // 4. Apply pagination

            var questionDtos = questions
                .OrderBy(q => q.CreatedAt)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)   
                .Select(q => new QuestionListDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Explaination = q.Explaination,

                    UsageCount = q.QuizQuestions.Count(qq =>
                        !qq.IsDeleted &&
                        !qq.Quiz.IsDeleted),

                    IsConfigured =
                        QuestionReadiness.IsConfigured(q)
                })
                .ToList();

            // 5. Create paginated result

            var result = new PaginatedResult<QuestionListDto>
            {
                Items = questionDtos,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };

            return RequestResponse<PaginatedResult<QuestionListDto>>
                .OK(result, 200);
        }
    }
}

