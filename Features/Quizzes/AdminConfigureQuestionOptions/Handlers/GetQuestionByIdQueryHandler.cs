using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class GetQuestionByIdQueryHandler : IRequestHandler<GetQuestionByIdQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Question, Guid> genericRepository;

        public GetQuestionByIdQueryHandler(IGenericRepository<Question,Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<bool>> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
        {
            var question = await genericRepository.GetByIdAsync(request.questionId);
            if(question==null)
            {
                var errors = new Dictionary<string, string[]>
                {
                    { "Question", new string []{"This Question Doesnot Exists"} }
                };
                return RequestResponse<bool>.Fail(404, errors);
            }
            return RequestResponse<bool>.OK(true, 200);

        }
    }
}

