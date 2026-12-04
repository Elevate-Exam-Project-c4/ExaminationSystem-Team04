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
        public async Task<RequestResponse<QuestionDetailsDto>> GetQuestionByIdAsync(GetQuestionByIdQuery query, CancellationToken cancellationToken)
        {
            // 1. Get question with its related data without tracking to improve performance

            var question = await _questionRepository
                .GetQueryable()
                        .AsNoTracking()
        .Where(q => q.Id == query.Id && !q.IsDeleted)
        .Select(q => new
        {
            q.Id,
            q.Text,
            q.Explaination,

            QuizUsages = q.QuizQuestions
    .Where(qq =>
        !qq.IsDeleted &&
        !qq.Quiz.IsDeleted)
    .OrderBy(qq => qq.Quiz.Title)
    .ThenBy(qq => qq.OrderIndex)
    .Select(qq => new QuestionQuizUsageDto
    {
        QuizId = qq.QuizId,
        QuizTitle = qq.Quiz.Title,
        QuizStatus = qq.Quiz.Status.ToString(),
        OrderIndex = qq.OrderIndex
    })
    .ToList(),

            ActiveOptions = q.QuestionOptions
                .Where(qo =>
                    !qo.IsDeleted &&
                    !qo.Option.IsDeleted)
                .Select(qo => new
                {
                    qo.OptionId,
                    OptionText = qo.Option.Text,
                    qo.IsCorrect,
                    qo.OrderIndex
                })
                .ToList()
        })
        .FirstOrDefaultAsync(cancellationToken);

            // 2. Check if question exists

            if (question == null)
            {
                return RequestResponse<QuestionDetailsDto>.Fail(404);
            }

            // 3. Check question readiness
            var activeOptions = question.ActiveOptions;

            var isConfigured =
                activeOptions.Count >= 2 &&

                activeOptions
                    .Select(x => x.OptionId)
                    .Distinct()
                    .Count() == activeOptions.Count &&

                activeOptions
                    .Select(x => x.OptionText.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == activeOptions.Count &&

                activeOptions.Count(x => x.IsCorrect) == 1 &&

                activeOptions.All(x => x.OrderIndex >= 0) &&

                activeOptions
                    .Select(x => x.OrderIndex)
                    .Distinct()
                    .Count() == activeOptions.Count; 

            // 4. Map question details

            var questionDetails = new QuestionDetailsDto
            {
                Id = question.Id,
                Text = question.Text,
                Explaination = question.Explaination,

                UsageCount = question.QuizUsages.Count,

                IsConfigured = isConfigured,

                QuizUsages = question.QuizUsages
            };

            return RequestResponse<QuestionDetailsDto>
                .OK(questionDetails, 200);

        }
    }
}
