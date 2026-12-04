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
        private readonly IGenericRepository<Question, Guid> genericRepository;

        public GetQuestionOptionsQueryHandler(IGenericRepository<Question, Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<QuestionOptionsDTO>> Handle(GetQuestionOptionsQuery request, CancellationToken cancellationToken)
        {

            var options = await genericRepository.GetAll().AsNoTracking().
                Where(q => q.Id == request.questionId && !q.IsDeleted).
                Select(q => new QuestionOptionsDTO
                {
                    QuestionId = request.questionId,
                    Choices = q.QuestionOptions.Where(qo => !qo.IsDeleted && !qo.Option.IsDeleted)
                    .OrderBy(qo => qo.OrderIndex)
                    .Select(x => new QuestionOptionItemDTO
                    {
                        IsCorrect = x.IsCorrect,
                        OrderIdex = x.OrderIndex,
                        Text = x.Option.Text,
                        OptionId = x.OptionId
                    }).ToList()

                }).FirstOrDefaultAsync();


            if (options == null)
            {
                return RequestResponse<QuestionOptionsDTO>.Fail(
                    404,
                    new Dictionary<string, string[]>
                    {
                        { "QuestionId", new[] { "Question not found." } }
                    });
            }


            return RequestResponse<QuestionOptionsDTO>.OK(options, 200);




        }
    }
}
