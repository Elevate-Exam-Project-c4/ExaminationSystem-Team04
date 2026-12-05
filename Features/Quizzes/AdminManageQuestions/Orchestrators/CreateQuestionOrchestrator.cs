using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators
{
    public class CreateQuestionOrchestrator
    {
        private readonly IGenericRepository<Question, Guid> _questionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateQuestionOrchestrator(IGenericRepository<Question, Guid> questionRepository, IUnitOfWork unitOfWork)
        {
            _questionRepository = questionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<Guid>> CreateQuestionAsync(CreateQuestionCommand createQuestion)
        {
            var question = new Question
            {
                Id = Guid.NewGuid(),
                Text = createQuestion.Text,
                Explaination = createQuestion.Explaination
            };
            await _questionRepository.AddAsync(question);
            await _unitOfWork.SaveChangesAsync();

            return RequestResponse<Guid>.OK(
                    question.Id,
                    201
                );
        }

    }
}
