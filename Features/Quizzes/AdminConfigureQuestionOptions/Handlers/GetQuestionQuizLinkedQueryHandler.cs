using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class GetQuestionQuizLinkedQueryHandler : IRequestHandler<GetQuestionQuizLinkedQuery, RequestResponse<List<QuestionQuizLinkDTO>>>
    {
        private readonly IGenericRepository<QuizQuestion, Guid> genericRepository;

        public GetQuestionQuizLinkedQueryHandler(IGenericRepository<QuizQuestion , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<List<QuestionQuizLinkDTO>>> Handle(GetQuestionQuizLinkedQuery request, CancellationToken cancellationToken)
        {
            var links = await genericRepository.GetAll().Where(x => x.QuestionId == request.questionId && !x.IsDeleted && !x.Quiz.IsDeleted)
                .Select(x => new QuestionQuizLinkDTO
                {
                    QuizId = x.QuizId,
                    IsPublished = x.Quiz.Status == Common.Enums.QuizStatus.published

                }).ToListAsync();

            return RequestResponse<List<QuestionQuizLinkDTO>>.OK(links, 200);

        }
    }
}
