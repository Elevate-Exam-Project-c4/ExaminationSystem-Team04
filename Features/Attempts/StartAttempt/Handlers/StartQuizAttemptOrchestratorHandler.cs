using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Interfaces;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Handlers
{
    public class StartQuizAttemptOrchestratorHandler : IRequestHandler<StartQuizAttemptOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator mediator;
        private readonly IUnitOfWork unitOfWork;
        private readonly IAttemptJobScheduler attemptJobScheduler;
        private readonly ILogger<StartQuizAttemptOrchestratorHandler> logger;

        public StartQuizAttemptOrchestratorHandler(IMediator mediator , IUnitOfWork unitOfWork , IAttemptJobScheduler attemptJobScheduler , ILogger<StartQuizAttemptOrchestratorHandler> logger)
        {
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
            this.attemptJobScheduler = attemptJobScheduler;
            this.logger = logger;
        }
        public async Task<RequestResponse<Guid>> Handle(StartQuizAttemptOrchestrator request, CancellationToken cancellationToken)
        {
            // check quiz exists
            var quizResponse = await mediator.Send(new GetQuizForAttemptQuery(request.quizId) , cancellationToken) ;
            if (!quizResponse.Success || quizResponse.Data == null)
            {
                return RequestResponse<Guid>.Fail(quizResponse.StatusCode, quizResponse.Errors);
            }
            // check student enrollement
            var dipolmaId = quizResponse.Data!.DipolmaId;
            var quizStartDate = quizResponse.Data.StartDate;
            var quizEndDate = quizResponse.Data.EndDate;

          
            // check active attempts.
            var activeAttemptsResponse = await mediator.Send(new GetStudentActiveAttemptQuery(request.studentId));
            if (!activeAttemptsResponse.Success)
            {
                return RequestResponse<Guid>.Fail(
                    activeAttemptsResponse.StatusCode,
                    activeAttemptsResponse.Errors);
            }
            if (activeAttemptsResponse.Data != null)
            {
                var activeAttemptData = activeAttemptsResponse.Data;
                // 1) if have active attempts with past deadline we should finalize it
                if (activeAttemptData.AttemptDeadline <= DateTime.UtcNow)
                {
                    var response = await mediator.Send(new FinalizeAttemptCommand(activeAttemptData.AttemptId , AutomaticSubmissionAndRecovery.Enums.AttemptFinalizationSource.automatic));
                    if (!response.Success)
                    {
                        return RequestResponse<Guid>.Fail(
                    500,
                        new Dictionary<string, string[]>
                    {
                    { "Attempt", new[] { "Failed to finalize the expired attempt." } }
                    });


                    }


                }
                // 2) has active attempt in the same quiz => return this attempt id
                else if (activeAttemptData.QuizId == request.quizId)
                {
                    return RequestResponse<Guid>.OK(activeAttemptData.AttemptId, 200);
                }
                // 3) has active attempt but in another quiz
                else
                {
                    return RequestResponse<Guid>.Fail(
                    409,
                 new Dictionary<string, string[]>
                    {
                { "Attempt", new[] { "You already have an active attempt for another quiz." } }
                  });
                }


            }

            var enrollementResponse = await mediator.Send(new CheckStudentEnrollementQuery(request.studentId, dipolmaId), cancellationToken);
            if (!enrollementResponse.Success)
            {
                return RequestResponse<Guid>.Fail(enrollementResponse.StatusCode, enrollementResponse.Errors);
            }

            // check max attempts. (count attempts > max attempts -> reject)
            var attemptsResponse = await mediator.Send(new GetFinalizedAttemptsCount(request.studentId, request.quizId));
            if (!attemptsResponse.Success)
            {
                return RequestResponse<Guid>.Fail(
                    attemptsResponse.StatusCode,
                    attemptsResponse.Errors);
            }
            if (quizResponse.Data.MaxtAttempts.HasValue && attemptsResponse.Data >= quizResponse.Data.MaxtAttempts.Value)
            {
                return RequestResponse<Guid>.Fail(409,

                     new Dictionary<string, string[]>
                    {
                         { "Attempt", new[] { "You have reached the maximum number of attempts for this quiz." } }
               });

            }
            // check quiz entry period
            var attemptStartDate= DateTime.UtcNow;
            if (attemptStartDate < quizStartDate || attemptStartDate>= quizEndDate)
            {
                var error = new Dictionary<string, string[]>
                {
                    { "Quiz" , new string[]{ "Quiz entry period is closed." } }
                    };
                return RequestResponse<Guid>.Fail(409, error);


            }



            // create attempt
         
            var attemptDeadline = attemptStartDate.AddMinutes(quizResponse.Data.DurationMinutes);
            var reviewRealsedAt = quizResponse.Data.EndDate.AddMinutes(quizResponse.Data.DurationMinutes);
            await using  var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {
                var createResponse = await mediator.Send(new CreateQuizAttemptCommand(request.studentId, request.quizId, attemptStartDate, attemptDeadline,
               quizResponse.Data.PassScore,reviewRealsedAt, quizResponse.Data.Title

               ));
                if (!createResponse.Success)
                {
                   await transaction.RollbackAsync();
                    return RequestResponse<Guid>.Fail(
                        createResponse.StatusCode,
                        createResponse.Errors);
                }
                // get quiz questions
                var questionsResponse = await mediator.Send(new GetQuizQuestionsForAttemptQuery(request.quizId), cancellationToken);
                
            
                if (!questionsResponse.Success || questionsResponse.Data == null)
                {
                    await transaction.RollbackAsync();
                    return RequestResponse<Guid>.Fail(
                        questionsResponse.StatusCode,
                        questionsResponse.Errors);
                }
                // save snapshots
                var snapshotResponse = await mediator.Send(new CreateAttemptSnapShotCommand(createResponse.Data, questionsResponse.Data), cancellationToken);

                if(!snapshotResponse.Success)
            {
                    await transaction.RollbackAsync(cancellationToken);
                    return RequestResponse<Guid>.Fail(
                        snapshotResponse.StatusCode,
                        snapshotResponse.Errors);



             }
               
                await transaction.CommitAsync(cancellationToken);
                try
                {
                    attemptJobScheduler.ScheduleAutoSubmit(createResponse.Data, attemptDeadline);
                }
                catch(Exception ex)
                {
                    logger.LogError(
                  ex,
                 "Failed to schedule auto-submission for attempt {AttemptId}",
                createResponse.Data
  );
                }
              
                return RequestResponse<Guid>.OK(createResponse.Data, 201);




            }
            catch(Exception ex)
            {

                logger.LogError(ex,
         "Failed to create attempt for Quiz {QuizId}, Student {StudentId}",
         request.quizId,
         request.studentId);

                await transaction.RollbackAsync(cancellationToken);

                throw;
            }
           
            
           

            

       


            

        }
    }
}
