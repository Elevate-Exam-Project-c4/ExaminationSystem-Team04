using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ViewCuurentAttemptQuestion.Handlers
{
    public class GetCurrentAttemptQuestionQueryHandler : IRequestHandler<GetCurrentAttemptQuestionQuery, RequestResponse<CurrentAttemptQuestionDTO>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepository;

        public GetCurrentAttemptQuestionQueryHandler(
            IGenericRepository<QuizAttempt, Guid> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }
        public async Task<RequestResponse<CurrentAttemptQuestionDTO>> Handle(GetCurrentAttemptQuestionQuery request, CancellationToken cancellationToken)
        {
            var serverTime = DateTime.UtcNow;
            var attempt = await _attemptRepository.GetAll()
               .AsNoTracking()
               .Where(x => x.Id == request.attemptId && !x.IsDeleted)
               .Select(a => new
               {
                   a.Id,
                   a.StudentId,
                   a.QuizId,
                   a.QuizTitleSnapShot,
                   a.AttemptStartDate,
                   a.AttemptDeadline,
                   a.Status,
                   a.CurrentQuestionIndex,
                   a.NavigationVersion,

                   TotalQuestions = a.Questions.Count(),

                   AnsweredQuestionsCount = a.Questions.Count(q =>
                       q.Answer != null &&
                       !q.Answer.IsDeleted &&
                       q.Answer.SelectedOptionId != null),

                   CurrentQuestion = a.Questions
                       .Where(q => q.OrderIndex == a.CurrentQuestionIndex)
                       .Select(q => new
                       {
                           q.Id,
                           q.QuestionText,


                           Options = q.Options
                               .OrderBy(o => o.OptionOrder)
                               .Select(o => new AttemptQuestionOptionDTO
                               {
                                   Id = o.Id,
                                   OrderIndex = o.OptionOrder,
                                   Text = o.OptionText
                               }).ToList(),

                           SelectedOptionId =
                               q.Answer != null && !q.Answer.IsDeleted
                                   ? q.Answer.SelectedOptionId
                                   : null,

                           AnswerRevision = q.Answer != null && !q.Answer.IsDeleted
                                   ? q.Answer.AnswerRevision
                                   : 0

                       })
                       .FirstOrDefault(),
                      

                   HasNextQuestion = a.Questions.Any(q =>
                       q.OrderIndex > a.CurrentQuestionIndex),

                   HasPreviousQuestion = a.Questions.Any(q =>
                       q.OrderIndex < a.CurrentQuestionIndex)
               })
               .FirstOrDefaultAsync(cancellationToken);

             if (attempt == null)
            {
                var errors = new Dictionary<string, string[]>
                {
                    {"Attempt" , new []{"Attempt Quiz doesnot Found"} }

                };
                return RequestResponse<CurrentAttemptQuestionDTO>.Fail(404, errors);
            }
            if (attempt!.StudentId != request.studentId)
            {
                var errors = new Dictionary<string, string[]>
                {
                    {"Student" , new []{"Attempt Quiz doesnot Belong To That student"} }

                };
                return RequestResponse<CurrentAttemptQuestionDTO>.Fail(409, errors);
            }
            if (attempt!.Status!= Common.Enums.QuizAttemptStatus.InProgress)
            {
                var errors = new Dictionary<string, string[]>
                {
                    {"Attempt" , new []{"Attempt Is not Active"} }

                };
                return RequestResponse<CurrentAttemptQuestionDTO>.Fail(409, errors);
            }
             if(attempt.AttemptDeadline <= serverTime)
            {
                var errors = new Dictionary<string, string[]>
                {
                    {"Attempt" , new []{"Attempt is Expired"} }

                };
                return RequestResponse<CurrentAttemptQuestionDTO>.Fail(409, errors);
            }
             if(attempt.CurrentQuestion == null)
            {
                var errors = new Dictionary<string, string[]>
                {
                    {"Attempt Question" , new []{"Attempt Question Doesnot Exists"} }

                };
                return RequestResponse<CurrentAttemptQuestionDTO>.Fail(404, errors);

            }

            var response = new CurrentAttemptQuestionDTO()
            {
                AttemptId = attempt.Id,
                QuizId = attempt.QuizId,
                StartDate = attempt.AttemptStartDate,
                AnsweredQuestionCount = attempt.AnsweredQuestionsCount,
                HasNextQuestion = attempt.HasNextQuestion,
                HasPreviousQuestion = attempt.HasPreviousQuestion,
                QuizTitle = attempt.QuizTitleSnapShot,
                Options = attempt.CurrentQuestion.Options,
                ServerTime = serverTime,
                TotalQuestions = attempt.TotalQuestions,
                CurrentQuestionText = attempt.CurrentQuestion.QuestionText,
                CurrentQuestionNumber = attempt.CurrentQuestionIndex + 1,
                CurrentQuestionId = attempt.CurrentQuestion.Id,
                NavigationRevision = attempt.NavigationVersion,
                SelectedOptionId = attempt.CurrentQuestion.SelectedOptionId,
                AnswerRevision = attempt.CurrentQuestion.AnswerRevision,
                Deadline = attempt.AttemptDeadline



            };
            return RequestResponse<CurrentAttemptQuestionDTO>.OK(response , 200);

        }
    }
}
