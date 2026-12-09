using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class CreateQuizAttemptCommandHandler : IRequestHandler<CreateQuizAttemptCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public CreateQuizAttemptCommandHandler(IGenericRepository<QuizAttempt , Guid> genericRepository ,IUnitOfWork unitOfWork )
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<Guid>> Handle(CreateQuizAttemptCommand request, CancellationToken cancellationToken)
        {
            var attempt = new QuizAttempt()
            {
                Id = Guid.NewGuid(),
                QuizId = request.QuizId,
                StudentId = request.StudentId,
                QuizTitleSnapShot = request.QuizTitleSnapShot,
                PassScoreSnapShot = request.PassScoreSnapShot,
                AttemptStartDate = request.AttemptStartDate,
                AttemptDeadline = request.AttemptDeadline,
                Status = Common.Enums.QuizAttemptStatus.InProgress,
                CurrentQuestionIndex = 0,
                IsPassed = false,
                NavigationVersion = 0,
                AttemptScore = 0,
                ReviewReleaseAt = request.ReviewReleaseAt
                
            };
            genericRepository.Add(attempt);
            var res = await unitOfWork.SaveChangesAsync();
            var error = new Dictionary<string, string[]>
            {
                { "AttemptQuiz",  new string[] { "Failed To Create Attempt Quiz" } } 
            };
           return res > 0 ? RequestResponse<Guid>.OK(attempt.Id, 201) :   RequestResponse<Guid>.Fail(400, error); 
        }
    }
}
