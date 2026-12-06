using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class FinalizeExpiredAttemptCommandHandler : IRequestHandler<FinlaizeExpiredAttemptCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public FinalizeExpiredAttemptCommandHandler(IGenericRepository<QuizAttempt , Guid> genericRepository , IUnitOfWork unitOfWork )
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }
        public  async Task<RequestResponse<bool>> Handle(FinlaizeExpiredAttemptCommand request, CancellationToken cancellationToken)
        {
            // when finshed exam 22 must reuse it here for score calculations
            var attempt = await genericRepository.GetAll().FirstOrDefaultAsync(x => x.Id == request.attemptId && !x.IsDeleted);
            // attempt doesnot exists
            if(attempt == null )
            {
                var error = new Dictionary<string, string[]>
                {
                    { "Attempt", new [] {"Attempt Doesnot exists" } } };
                return RequestResponse<bool>.Fail(404,error);
            }
            // attempt is not in progress (doesnot need to finalize)
            if(attempt.Status!= Common.Enums.QuizAttemptStatus.InProgress)
            {
                return RequestResponse<bool>.OK(true, 200);
            }
            // deadline >  now so we  cannot finalize
            if(attempt.AttemptDeadline > DateTime.UtcNow)
            {
                var error = new Dictionary<string, string[]>
                {
                    { "Attempt", new [] {"Attempt DeadLine Hasnot Passed Yet." } } };
                return RequestResponse<bool>.Fail(409, error);
            }
            attempt.Status = Common.Enums.QuizAttemptStatus.TimeOut;
            attempt.SubmittedAt = DateTime.UtcNow;

            genericRepository.Update(attempt);

            var result = await unitOfWork.SaveChangesAsync();
            var errorInUpdating = new Dictionary<string, string[]>
                {
                    { "Attempt", new [] {"Failed To Finalize The Attempt" } } };

            return result > 0
                ? RequestResponse<bool>.OK(true, 200)
                : RequestResponse<bool>.Fail( 400 , errorInUpdating);


        }
    }
}
