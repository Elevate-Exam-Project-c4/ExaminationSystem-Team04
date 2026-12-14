using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public class GetAttemptScoreSummaryQueryHandler : IRequestHandler<GetAttemptScoreSummaryQuery, RequestResponse<AttemptScoreSummaryDTO>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public GetAttemptScoreSummaryQueryHandler(IGenericRepository<QuizAttempt , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public async Task<RequestResponse<AttemptScoreSummaryDTO>> Handle(GetAttemptScoreSummaryQuery request, CancellationToken cancellationToken)
        {
            var attemptInfo = await genericRepository.GetAll()
             .AsNoTracking()
             .Where(x => x.Id == request.AttemptId && !x.IsDeleted)
              .Select(x => new
      {
                x.StudentId,
                 x.Status
    })
    .FirstOrDefaultAsync(cancellationToken);

            if (attemptInfo == null)
            {
                return RequestResponse<AttemptScoreSummaryDTO>.Fail(
                    404,
                    new Dictionary<string, string[]>
                    {
                        ["Attempt"] = new[] { "Attempt not found." }
                    });
            }

            if (attemptInfo.StudentId != request.StudentId)
            {
                return RequestResponse<AttemptScoreSummaryDTO>.Fail(
                    403,
                    new Dictionary<string, string[]>
                    {
                        ["Attempt"] = new[] { "You are not authorized to access this attempt." }
                    });
            }

            if (attemptInfo.Status == QuizAttemptStatus.InProgress)
            {
                return RequestResponse<AttemptScoreSummaryDTO>.Fail(
                    409,
                    new Dictionary<string, string[]>
                    {
                        ["Attempt"] = new[] { "Attempt has not been finalized." }
                    });
            }


            var summary = await genericRepository.GetAll().AsNoTracking()
                .Where(x => x.StudentId == request.StudentId && x.Id == request.AttemptId && !x.IsDeleted)
                .Select(x => new AttemptScoreSummaryDTO
                {
                    Score = x.AttemptScore,
                    AttemptId = x.Id,
                    TotalQuestions = x.Questions.Count(),
                    IsPassed = x.IsPassed,
                    SubmittedAt = x.SubmittedAt,
                    AnsweredQuestions = x.Questions.Count(q => q.Answer != null && !q.Answer.IsDeleted && q.Answer.SelectedOptionId.HasValue),
                    UnansweredQuestions = x.Questions.Count(q => q.Answer == null || q.Answer.IsDeleted || !q.Answer.SelectedOptionId.HasValue),
                    FinalStatus = x.Status,
                    PassScoreSnapshot = x.PassScoreSnapShot,
                    BestFinalizedScore =  genericRepository.GetAll().Where(a =>
                            a.StudentId == x.StudentId &&
                            a.QuizId == x.QuizId &&
                            !a.IsDeleted &&
                            (a.Status == QuizAttemptStatus.Submitted ||
                             a.Status == QuizAttemptStatus.TimeOut))

                    .Max(x => x.AttemptScore),
                    DetailedReviewReleaseAt = x.ReviewReleaseAt,
                    DetailedReviewAvailable =
                        DateTime.UtcNow >= x.ReviewReleaseAt
                        && !genericRepository.GetAll().Any(otherAttempt => otherAttempt.QuizId == x.QuizId && !otherAttempt.IsDeleted && otherAttempt.Status == QuizAttemptStatus.InProgress)
                      




                }).FirstOrDefaultAsync(cancellationToken);
            if (summary == null)
            {
                return RequestResponse<AttemptScoreSummaryDTO>.Fail(
                    404,
                    new Dictionary<string, string[]>
                    {
                        ["Attempt"] = new[] { "Attempt not found." }
                    });
            }
            if (summary.FinalStatus == QuizAttemptStatus.InProgress)
            {
                return RequestResponse<AttemptScoreSummaryDTO>.Fail(
                    409,
                    new Dictionary<string, string[]>
                    {
                        ["Attempt"] = new[] { "Attempt has not been finalized." }
                    });
            }
            return RequestResponse<AttemptScoreSummaryDTO>.OK(summary, 200);

        }
    }
}
