using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ReviewAttempt.DTOs;
using exam_system.Features.Attempts.ReviewAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ReviewAttempt.Handlers
{
    public class ReviewAttemptQueryHandler : IRequestHandler<ReviewAttemptQuery, RequestResponse<ReviewAttemptDTO>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public ReviewAttemptQueryHandler(IGenericRepository<QuizAttempt  , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<ReviewAttemptDTO>> Handle(ReviewAttemptQuery request, CancellationToken cancellationToken)
        {
            // retrieve needed attempt data
            var attempt = await genericRepository.GetAll().Where(a => a.Id == request.attemptId && !a.IsDeleted)
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.Status,
                    x.StudentId,
                    x.AttemptDeadline,
                    Questions = x.Questions
                    .OrderBy(q => q.OrderIndex)
                    .Select(q => new
                    {
                        q.OrderIndex,
                        IsAnswered = q.Answer != null && !q.Answer.IsDeleted && q.Answer.SelectedOptionId != null
                    }).ToList()

                }).FirstOrDefaultAsync(cancellationToken);

            // check if attempt exist.
            if(attempt == null)
            {
                var error = new Dictionary<string, string[]>()
                {
                    { "Attempt", new [] { $" Attempt With Id : {request.attemptId} Doesnot Exists"} }
                };
                return RequestResponse<ReviewAttemptDTO>.Fail(404, error);

            }

            // chexk Ownership
            if(attempt.StudentId !=request.studentId)
            {
                var error = new Dictionary<string, string[]>()
                {
                    { "Student", new [] { "You arenot Authorized to review this attempt"} }
                };
                return RequestResponse<ReviewAttemptDTO>.Fail(403, error);

            }

            // check if attempt is not in progress

            if(attempt.Status != Common.Enums.QuizAttemptStatus.InProgress)
            {
                var error = new Dictionary<string, string[]>()
                {
                    { "AttemptStatus", new [] { "Only Active Attempts Can be reviewed"} }
                };
                return RequestResponse<ReviewAttemptDTO>.Fail(409, error);

            }

            // check if the deadline gone or pass
            if(attempt.AttemptDeadline <= DateTime.UtcNow)
            {
                var error = new Dictionary<string, string[]>()
                {
                    { "AttemptDeadline", new [] { "The attempt has been expired"} }
                };
                return RequestResponse<ReviewAttemptDTO>.Fail(409, error);

            }

            // prepare result
            var answeredCount = attempt.Questions.Count(q => q.IsAnswered);
            var unansweredCount = attempt.Questions.Count() - answeredCount;

            var result = new ReviewAttemptDTO()
            {
                AttemptId = attempt.Id,
                TotalQuestions = attempt.Questions.Count(),
                AnsweredCount = answeredCount,
                UnAnsweredCount = unansweredCount,
                Questions = attempt.Questions.Select((x , index) => new ReviewAttemptQuestionDTO
                {
                    IsAnswered = x.IsAnswered,
                    QuestionNumber = index +1

                }).ToList()
            };
            return RequestResponse<ReviewAttemptDTO>.OK(result, 200);






        }
    }
}
