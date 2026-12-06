using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class GetQuizForAttemptQueryHandler : IRequestHandler<GetQuizForAttemptQuery, RequestResponse<QuizForAttemptDTO>>
    {
        private readonly IGenericRepository<Quiz, Guid> genericRepository;

        public GetQuizForAttemptQueryHandler(IGenericRepository<Quiz,Guid> genericRepository )
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<QuizForAttemptDTO>> Handle(GetQuizForAttemptQuery request, CancellationToken cancellationToken)
        {
            var quiz = await genericRepository.GetAll().AsNoTracking().Where(q => q.Id == request.quizId && !q.IsDeleted)
                .Select(q => new
                {
                    q.Id,
                    q.Status,
                    q.Title,
                    q.DiplomaId,
                    q.StartDate,
                    q.EndDate,
                    q.DurationMintues,
                    q.PassScore,
                    q.MaxAttempts
                }).FirstOrDefaultAsync(cancellationToken);
            // check quiz is exists
            if(quiz==null )
            {

                var error = new Dictionary<string, string[]>
                {
                    { "Quiz" , new string [] {"Quiz Not Found."} }

                };
                return RequestResponse<QuizForAttemptDTO>.Fail(404, error);
                 
                  
            }
            // check quiz published
            if(quiz.Status!= Common.Enums.QuizStatus.published)
            {

                var error = new Dictionary<string, string[]>
                {
                    { "Quiz" , new string [] {"Quiz Is not Published Yet."} }

                };
                return RequestResponse<QuizForAttemptDTO>.Fail(409, error);

            }
            var data = new QuizForAttemptDTO()
            {
                DurationMinutes = quiz.DurationMintues,
                EndDate = quiz.EndDate,
                Title = quiz.Title,
                Id = quiz.Id,
                MaxtAttempts = quiz.MaxAttempts,
                StartDate = quiz.StartDate,
                DipolmaId = quiz.DiplomaId,
                PassScore = quiz.PassScore,
                


               
            };
            return RequestResponse<QuizForAttemptDTO>.OK(data, 200);
        }
    }
}
