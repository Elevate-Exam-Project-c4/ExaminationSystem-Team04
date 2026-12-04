using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;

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
            var questions = await _questionRepository.GetAllAsync();

            questions = questions
                .Where(q => !q.IsDeleted)
                .ToList();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                questions = questions
                    .Where(q => q.Text.Contains(
                        request.SearchTerm,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var totalCount = questions.Count;

            var items = questions
                .OrderBy(q => q.Text)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(q => new QuestionListDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Explanation = q.Explaination
                })
                .ToList();

            var response = new PaginatedResult<QuestionListDto>
            {
                Items = items,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };

            return RequestResponse<PaginatedResult<QuestionListDto>>.OK(
                response,
                200
            );
        }
    }
}

