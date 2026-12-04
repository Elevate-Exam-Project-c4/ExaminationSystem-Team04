using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;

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
            var question = await _questionRepository.GetByIdAsync(query.Id);
            if (question == null || question.IsDeleted)
            {
                return RequestResponse<QuestionDetailsDto>.Fail(404);
            }
            
            var questionDetails = new QuestionDetailsDto
            {
                Id = question.Id,
                Text = question.Text,
                Explaination = question.Explaination
            };

            return RequestResponse<QuestionDetailsDto>.OK(
                questionDetails,
                200
            );
        }
    }
}
