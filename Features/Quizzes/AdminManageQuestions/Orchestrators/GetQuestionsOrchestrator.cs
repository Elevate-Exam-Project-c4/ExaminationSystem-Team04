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
            GetQuestionsQuery request, CancellationToken cancellationToken)
        {
            var query = _questionRepository
        .GetQueryable()
        .AsNoTracking()
        .Where(q => !q.IsDeleted);


            // 2. Apply search in SQL instead of in-memory to improve performance
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.Trim();

                query = query.Where(q =>
                    EF.Functions.Like(q.Text, $"%{searchTerm}%"));
            }

            // 3. Get total count before pagination
            var totalCount = await query.CountAsync(cancellationToken);

            // 4. Calculate pagination offset safely
            var offset = checked((int)(
                ((long)request.PageIndex - 1) * request.PageSize));

            // 5. Apply ordering, pagination and projection in SQL
            var questionDtos = await query
                .OrderBy(q => q.CreatedAt)
                .ThenBy(q => q.Id)
                .Skip(offset)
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
                        q.QuestionOptions.Count(qo =>
                            !qo.IsDeleted &&
                            !qo.Option.IsDeleted) >= 2
                        &&
                        q.QuestionOptions
                            .Where(qo =>
                                !qo.IsDeleted &&
                                !qo.Option.IsDeleted)
                            .Select(qo => qo.OptionId)
                            .Distinct()
                            .Count()
                            ==
                        q.QuestionOptions.Count(qo =>
                            !qo.IsDeleted &&
                            !qo.Option.IsDeleted)
                        &&
                        q.QuestionOptions
                            .Where(qo =>
                                !qo.IsDeleted &&
                                !qo.Option.IsDeleted)
                            .Select(qo => qo.Option.Text.Trim().ToLower())
                            .Distinct()
                            .Count()
                            ==
                        q.QuestionOptions.Count(qo =>
                            !qo.IsDeleted &&
                            !qo.Option.IsDeleted)
                        &&
                        q.QuestionOptions.Count(qo =>
                            !qo.IsDeleted &&
                            !qo.Option.IsDeleted &&
                            qo.IsCorrect) == 1
                        &&
                        q.QuestionOptions
                            .Where(qo =>
                                !qo.IsDeleted &&
                                !qo.Option.IsDeleted)
                            .Select(qo => qo.OrderIndex)
                            .Distinct()
                            .Count()
                            ==
                        q.QuestionOptions.Count(qo =>
                            !qo.IsDeleted &&
                            !qo.Option.IsDeleted)
                        &&
                        !q.QuestionOptions.Any(qo =>
                            !qo.IsDeleted &&
                            !qo.Option.IsDeleted &&
                            qo.OrderIndex < 0)
                })
                .ToListAsync(cancellationToken);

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

