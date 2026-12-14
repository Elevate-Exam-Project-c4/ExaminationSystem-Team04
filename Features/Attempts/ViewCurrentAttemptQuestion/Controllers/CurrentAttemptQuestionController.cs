using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.ViewModels;
using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrentAttemptQuestionController : ControllerBase
    {
        private readonly IMediator mediator;





        public CurrentAttemptQuestionController(IMediator mediator)
        {

            this.mediator = mediator;
        }
        //get api/currentAttemptQuestion/{attemptId}
        [HttpGet("{attemptId:guid}/{studentId:guid}")]
        public async Task<IActionResult> GetCurrentAttemptQuestion(Guid attemptId , Guid studentId)
        {
            //if (User.Identity?.IsAuthenticated != true || !Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId) || Guid.Empty == studentId)
            //{
            //    return Unauthorized();
            //}
            var response = await mediator.Send(new GetCurrentAttemptQuestionQuery(attemptId, studentId));
            if (!response.Success || response.Data == null)
            {
                return StatusCode(
                    response.StatusCode,
                    EndpointResponse.Fail(
                        response.StatusCode,
                        "Failed to retrieve current attempt question.",
                        response.Errors));



            }

            var data = new CurrentAttemptQuestionViewModel
            {
                AttemptId = response.Data.AttemptId,
                AnswerRevision = response.Data.AnswerRevision,
                Deadline = response.Data.Deadline,
                QuizId = response.Data.QuizId,
                QuizTitle = response.Data.QuizTitle,
                SelectedOptionId = response.Data.SelectedOptionId,
                CurrentQuestionText = response.Data.CurrentQuestionText,
                AnsweredQuestionCount = response.Data.AnsweredQuestionCount,
                HasNextQuestion = response.Data.HasNextQuestion,
                CurrentQuestionNumber = response.Data.CurrentQuestionNumber,
                HasPreviousQuestion = response.Data.HasPreviousQuestion,
                ServerTime = response.Data.ServerTime,
                TotalQuestions = response.Data.TotalQuestions,
                StartDate = response.Data.StartDate,
                NavigationRevision = response.Data.NavigationRevision,
                CurrentQuestionId = response.Data.CurrentQuestionId,
                
                Options = response.Data.Options.Select(o =>
                    new AttemptQuestionOptionViewModel
                    {
                        Id = o.Id,
                        Text = o.Text,
                        OrderIndex = o.OrderIndex
                    }).ToList()

            };
            return StatusCode(response.StatusCode,EndpointResponse<CurrentAttemptQuestionViewModel>.OK(data, 200, "Current Attempt Question Returned Sucessfully"));

        }
    }
}
