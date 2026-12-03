using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class GetQuestionOptionsQueryHandler : IRequestHandler<GetQuestionOptionsQuery, RequestResponse<QuestionOptionsDTO>>
    {
        private readonly IGenericRepository<QuestionOption, Guid> genericRepository;

        public GetQuestionOptionsQueryHandler(IGenericRepository<QuestionOption, Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<QuestionOptionsDTO>> Handle(GetQuestionOptionsQuery request, CancellationToken cancellationToken)
        {

            var options = await genericRepository.GetAll().Where(x => x.QuestionId == request.questionId && !x.IsDeleted)
                         .OrderBy(x => x.OrderIndex)
                         .Select(x => new QuestionOptionItemDTO
                         {
                             IsCorrect = x.IsCorrect,
                             OptionId = x.OptionId,
                             Text = x.Option.Text,
                             OrderIdex = x.OrderIndex,
                         }).ToListAsync();


            var response = new QuestionOptionsDTO()
            {
                Choices = options,
                QuestionId = request.questionId,

            };

            return RequestResponse<QuestionOptionsDTO>.OK(response, 200);




        }
    }
}
