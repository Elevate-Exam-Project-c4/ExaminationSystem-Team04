using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class CheckQuizAttemptsQueryHandler : IRequestHandler<CheckQuizAttemptsQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public CheckQuizAttemptsQueryHandler(IGenericRepository<QuizAttempt, Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<bool>> Handle(CheckQuizAttemptsQuery request, CancellationToken cancellationToken)
        {
            //no linked quiz to check
            if(!request.quizIds.Any())
            {
            
                return RequestResponse<bool>.OK(false);
            }
            var hasAttempts = await genericRepository.GetAll().AnyAsync(x => request.quizIds.Contains(x.QuizId));
            return RequestResponse<bool>.OK(hasAttempts);

        }
    }
}
