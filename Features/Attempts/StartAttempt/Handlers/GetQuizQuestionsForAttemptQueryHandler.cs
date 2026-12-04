using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class GetQuizQuestionsForAttemptQueryHandler : IRequestHandler<GetQuizQuestionsForAttemptQuery, RequestResponse<List<QuestionForAttemptDTO>>>
    {
        private readonly IGenericRepository<QuizQuestion, Guid> genericRepository;

        public GetQuizQuestionsForAttemptQueryHandler(IGenericRepository<QuizQuestion , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<List<QuestionForAttemptDTO>>> Handle(GetQuizQuestionsForAttemptQuery request, CancellationToken cancellationToken)
        {
            var questions = await genericRepository.GetAll()
                .Where(x => x.QuizId == request.quizId && !x.IsDeleted && !x.Question.IsDeleted)
                .OrderBy(x => x.OrderIndex).
                 Select(qq => new QuestionForAttemptDTO(
                    qq.QuestionId,
                    qq.Question.Text,
                    qq.Question.Explaination,
                    qq.OrderIndex,
                    qq.Question.QuestionOptions
                        .Where(qo => !qo.IsDeleted && !qo.Option.IsDeleted)
                        .OrderBy(qo => qo.OrderIndex)
                        .Select(qo => new OptionForAttemptDTO(
                            qo.OptionId,
                            qo.Option.Text,
                            qo.IsCorrect,
                            qo.OrderIndex
                        ))
                        .ToList()
                ))
                .ToListAsync();


            if (!questions.Any())
            {
                return RequestResponse<List<QuestionForAttemptDTO>>.Fail(
                    409,
                    new Dictionary<string, string[]>
                    {
                        { "Questions", new[] { "Quiz has no available questions." } }
                    });
            }

            return RequestResponse<List<QuestionForAttemptDTO>>.OK(
                questions, 200);
        }
    }
}
