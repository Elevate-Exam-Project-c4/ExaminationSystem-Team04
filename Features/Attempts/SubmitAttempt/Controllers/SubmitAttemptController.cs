using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using exam_system.Features.Attempts.SubmitAttempt.Queries;
using exam_system.Features.Attempts.SubmitAttempt.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Attempts.SubmitAttempt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles="Student")]
    public class SubmitAttemptController : ControllerBase
    {
        private readonly IMediator mediator;

        public SubmitAttemptController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        // Note: Student ID is temporary until Identity is completed.

        [HttpPost("{attemptId:guid}/{studentId:Guid}")]
        public async Task<IActionResult> SubmitAttempt(Guid attemptId , Guid studentId)
        {
            //if (User.Identity?.IsAuthenticated != true || !Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId) || Guid.Empty == studentId)
            //{
            //    return Unauthorized();
            //}
            var response = await mediator.Send(
                new SubmitAttemptOrchestrator(attemptId, studentId));

            if (!response.Success)
            {
                return StatusCode(
                    response.StatusCode,
                    EndpointResponse.Fail(
                        response.StatusCode,
                        "Failed to submit the attempt",
                        response.Errors));
            }

            return StatusCode(


                //

                response.StatusCode,
                EndpointResponse<bool>.OK(
                    response.Data,
                    response.StatusCode,
                    "Attempt submitted successfully"));
        }
        // GET api/SubmitAttempt/{attemptId}/summary?studentId={studentId}
        [HttpGet("{attemptId:guid}/summary")]
        public async Task<IActionResult> GetAttemptSummary(
            Guid attemptId,
            [FromQuery] Guid studentId)
        {
            var response = await mediator.Send(
                new GetAttemptScoreSummaryQuery(attemptId, studentId));

            if (!response.Success || response.Data is null)
            {
                return StatusCode(
                    response.StatusCode,
                    EndpointResponse.Fail(
                        response.StatusCode,
                        "Failed to retrieve attempt summary",
                        response.Errors));
            }
            /// 
            var data = new AttemptScoreSummaryViewModel()
            {
                AnsweredQuestions = response.Data.AnsweredQuestions,
                AttemptId = response.Data.AttemptId,
                BestFinalizedScore = response.Data.BestFinalizedScore,
                DetailedReviewAvailable = response.Data.DetailedReviewAvailable,
                DetailedReviewReleaseAt = response.Data.DetailedReviewReleaseAt,
                FinalStatus = response.Data.FinalStatus,
                PassScoreSnapshot = response.Data.PassScoreSnapshot,
                Score = response.Data.Score,
                IsPassed = response.Data.IsPassed,
                UnansweredQuestions = response.Data.UnansweredQuestions,
                SubmittedAt = response.Data.SubmittedAt,
                TotalQuestions = response.Data.TotalQuestions,
            };

            return StatusCode(
                response.StatusCode,
                EndpointResponse<AttemptScoreSummaryViewModel>.OK(
                   data,
                    response.StatusCode,
                    "Attempt summary retrieved successfully"));
        }
    }
}
