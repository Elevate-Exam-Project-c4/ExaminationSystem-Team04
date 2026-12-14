using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers
{
    public class ResumeAttemptQueryHandler : IRequestHandler<ResumeAttemptQuery, RequestResponse<ResumeAttemptDTO>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> genericRepository;

        public ResumeAttemptQueryHandler(IGenericRepository<QuizAttempt , Guid> genericRepository)
        {
            this.genericRepository = genericRepository;
        }




        public async Task<RequestResponse<ResumeAttemptDTO>> Handle(ResumeAttemptQuery request, CancellationToken cancellationToken)
        {
            // get the attempt 
            var attempt = await genericRepository.GetAll().AsNoTracking()
                               .Where(x => x.Id == request.attemptId && !x.IsDeleted)
                               .Select(a => new
                               {
                                   a.Id,
                                   a.StudentId,
                                   a.QuizId,
                                   a.Status,
                                   a.AttemptStartDate,
                                   a.AttemptDeadline,
                                   a.NavigationVersion,
                                   a.CurrentQuestionIndex,
                                   a.QuizTitleSnapShot,
                                   TotalQuestions = a.Questions.Count(),

                                   AnsweredQuestionsCount = a.Questions.Count(q =>
                                       q.Answer != null &&
                                       !q.Answer.IsDeleted &&
                                       q.Answer.SelectedOptionId != null),

                                   CurrentQuestion = a.Questions
    .Where(q => q.OrderIndex == a.CurrentQuestionIndex)
                                   .Select(q => new
                                   {
                                       q.OriginalQuestionId,
                                       q.Id,
                                       q.QuestionText,
                                       q.OrderIndex,
                                       Options = q.Options.OrderBy(o => o.OptionOrder).
                                       Select(o => new
                                       {
                                           o.Id,
                                           o.OptionText,
                                           o.OptionOrder
                                       }).ToList(),
                                       AnswerRevision = q.Answer!=null && !q.Answer.IsDeleted
                                       ?    q.Answer.AnswerRevision  : 0,

                                       SavedSelectedOptionId = q.Answer != null && !q.Answer.IsDeleted

                                    ? q.Answer.SelectedOptionId
                                    : null,

                                   }).FirstOrDefault()
                                   
                                   

                               }
                               ).FirstOrDefaultAsync(cancellationToken);




            // check exristence
            if(attempt == null)
            {
                var error = new Dictionary<string, string[]>
                {
                    { "Attempt", new string[] {"The Attempt Not Found"} } };
                 return RequestResponse<ResumeAttemptDTO>.Fail(404, error);
            }
            // check ownership
            if(attempt.StudentId !=request.studentId)
            {
                var error = new Dictionary<string, string[]>
                {
                    { "OwnerShip", new string[] {"You Are Not Allowed to resume this Attempt"} } };

                return RequestResponse<ResumeAttemptDTO>.Fail(403, error);

            }
            // check status 
            if(attempt.Status != Common.Enums.QuizAttemptStatus.InProgress)
            {
                var error = new Dictionary<string, string[]>
                {
                    { "Status", new string[] {"This Attempt Is No Longer Active"} } };

                return RequestResponse<ResumeAttemptDTO>.Fail(409, error);

            }
            // check deadline
            var now = DateTime.UtcNow;
            if(now >=attempt.AttemptDeadline)
            {
                var error = new Dictionary<string, string[]>
    {
        { "Deadline", new[] { "This attempt has expired and cannot be resumed." } }
    };

                return RequestResponse<ResumeAttemptDTO>.Fail(409, error);

            }
            // check saved position
           
            var SavedPosition = attempt.CurrentQuestionIndex;

            var CurrentQuestion = attempt.CurrentQuestion;
               

            if (CurrentQuestion == null)
            {
                var error = new Dictionary<string, string[]>
           {
        { "Position", new[] { "The Saved Question Position is Invalid" } }
           };

                return RequestResponse<ResumeAttemptDTO>.Fail(409, error);
            }
            // get answered questions
            var answeredQuestions = attempt.AnsweredQuestionsCount;



            var response = new ResumeAttemptDTO()
            {
                AttemptId = attempt.Id,
                AnsweredQuestions = answeredQuestions,
                AttemptDeadline = attempt.AttemptDeadline,
                AttemptStartDate = attempt.AttemptStartDate,
                QuizId = attempt.QuizId,
                QuizTitle = attempt.QuizTitleSnapShot,

                AnswerRevision = CurrentQuestion.AnswerRevision,
                CurrentQuestionIndex = SavedPosition,
                TotalQuestions = attempt.TotalQuestions,

                CanGoNext = SavedPosition < attempt.TotalQuestions - 1,
                CanGoPrevious = SavedPosition > 0,

                NavigationVersion = attempt.NavigationVersion,
                ServerTimeUtc = now,

                DurationMinutes = (int)(
                    attempt.AttemptDeadline - attempt.AttemptStartDate
                ).TotalMinutes,

                CurrentQuestion = new ResumeCurrentQuestionDTO()
                {
                    AttemptQuestionId = CurrentQuestion.Id,
                    OriginalQuestionId = CurrentQuestion.OriginalQuestionId,
                    QuestionText = CurrentQuestion.QuestionText,
                    OrderIndex = CurrentQuestion.OrderIndex,

                    SavedSelectedOptionId = CurrentQuestion.SavedSelectedOptionId,

                    Options = CurrentQuestion.Options
                        .Select(o => new ResumeOptionDTO()
                        {
                            OptionId = o.Id,
                            OptionText = o.OptionText,
                            OrderIndex = o.OptionOrder
                        })
                        .ToList()
                }
            };

            return RequestResponse<ResumeAttemptDTO>.OK(response, 200);






        }
    }
}
