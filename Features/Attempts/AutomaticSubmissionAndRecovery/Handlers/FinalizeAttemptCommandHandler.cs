using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Enums;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
{
    public class FinalizeAttemptCommandHandler : IRequestHandler<FinalizeAttemptCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public FinalizeAttemptCommandHandler(IGenericRepository<QuizAttempt , Guid> genericRepository , IUnitOfWork unitOfWork )
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(FinalizeAttemptCommand request, CancellationToken cancellationToken)
        {
            var data = await genericRepository.GetAll()
                .Where(x => x.Id == request.attemptId && !x.IsDeleted)
                .Select(x => new
                {
                    Attempt = x,

                    Questions = x.Questions.Select(q => new
                    {
                        SelectedOptionId =
                            q.Answer != null && !q.Answer.IsDeleted
                                ? q.Answer.SelectedOptionId
                                : null,

                        CorrectOptionIds = q.Options
                            .Where(o => o.IsCorrect)
                            .Select(o => o.Id)
                            .ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (data == null)
            {
                var errors = new Dictionary<string, string[]>
                {
                    { "Attempt", new []{ "Attempt Doesnot Exists"} } };
                return RequestResponse<bool>.Fail(404, errors);
            }
            var attempt = data.Attempt;
            // donnot need finalize
            if(attempt.Status !=Common.Enums.QuizAttemptStatus.InProgress)
            {
                return RequestResponse<bool>.OK(true,200);
            }
            bool IsTimedOut = DateTime.UtcNow >= attempt.AttemptDeadline;
            int totalQuestions = data.Questions.Count();
            if(request.source == AttemptFinalizationSource.automatic && !IsTimedOut)
            {
                return RequestResponse<bool>.Fail(
      409,
      new Dictionary<string, string[]>
      {
            { "Attempt", new[] { "Attempt deadline has not passed." } }
      });
            }

            if(totalQuestions == 0)
            {
                var errors = new Dictionary<string, string[]>
                {
                    { "Attempt", new []{ "Attempt Doesnot Have Questions"} } };
                return RequestResponse<bool>.Fail(400, errors);
            }
            int correctAnswers = data.Questions.Count(q => q.SelectedOptionId.HasValue && q.CorrectOptionIds.Contains(q.SelectedOptionId.Value));
            decimal score = Math.Round((decimal)correctAnswers / totalQuestions * 100 ,2);
            attempt.AttemptScore = score;
            attempt.IsPassed = score >= attempt.PassScoreSnapShot;
            attempt.Status = IsTimedOut
            ? QuizAttemptStatus.TimeOut
            : QuizAttemptStatus.Submitted;

            attempt.SubmittedAt = IsTimedOut ? attempt.AttemptDeadline : DateTime.UtcNow;
            genericRepository.Update(attempt);

            try
            {
              await  unitOfWork.SaveChangesAsync();

            }catch(DbUpdateConcurrencyException)
            {
                var SavedOne = await genericRepository.GetAll().AsNoTracking()
                    .Where(x => x.Id == request.attemptId && !x.IsDeleted)
                    .Select(x => new
                    {
                        x.Status
                    }).FirstOrDefaultAsync();
               
                if(SavedOne!=null && SavedOne.Status != QuizAttemptStatus.InProgress)
                {
                    return RequestResponse<bool>.OK(true, 200);
                }
                return RequestResponse<bool>.Fail(
       409,
       new Dictionary<string, string[]>
       {
            {
                "Attempt",
                new[] { "Attempt was modified concurrently. Please retry." }
            }
       });

            }


            return RequestResponse<bool>.OK(true, 200);


        }
    }
}
