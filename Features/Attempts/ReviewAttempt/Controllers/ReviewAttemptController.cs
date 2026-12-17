using exam_system.Features.Attempts.ReviewAttempt.Queries;
using exam_system.Features.Attempts.ReviewAttempt.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Attempts.ReviewAttempt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Student")]
    public class ReviewAttemptController : ControllerBase
    {
        private readonly IMediator mediator;

        public ReviewAttemptController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        // Note: studentId is temp here

        [HttpGet("{attemptId:guid}/{studentId:guid}")]
        public async Task<IActionResult> ReviewAttempt(Guid attemptId , Guid studentId , CancellationToken ct)
        {


            // 1. Get authenticated student ID
            //if (!Guid.TryParse(
            //    User.FindFirstValue(ClaimTypes.NameIdentifier),
            //    out var studentId) || studentId == Guid.Empty)
            //{
            //    return Unauthorized();
            //}
            var response = await  mediator.Send(new ReviewAttemptQuery(attemptId, studentId), ct);
            if(!response.Success || response.Data is null)
            {
                return StatusCode(response.StatusCode, EndpointResponse.Fail(response.StatusCode, "Failed To Review The attempt", response.Errors));
            }
            var dto = response.Data!;
            var vm = new ReviewAttemptViewModel()
            {
                AnsweredCount = dto.AnsweredCount,
                AttemptId = attemptId,
                Questions = dto.Questions.Select(x => new ReviewAttemptQuestionViewModel()
                {
                    IsAnswered = x.IsAnswered,
                    QuestionNumber = x.QuestionNumber

                }).ToList(),
                TotalQuestions = dto.TotalQuestions,
                UnAnsweredCount = dto.UnAnsweredCount

            };
            return StatusCode(response.StatusCode, EndpointResponse<ReviewAttemptViewModel>.OK(vm, response.StatusCode, "Reviewing attempt sucessfully"));
        }
        

     



    }
}
