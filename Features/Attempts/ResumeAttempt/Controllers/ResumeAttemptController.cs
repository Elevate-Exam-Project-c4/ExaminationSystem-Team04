using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using exam_system.Features.Attempts.ResumeAttempt.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Attempts.ResumeAttempt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize(Roles ="Student")]
    public class ResumeAttemptController : ControllerBase
    {
        private readonly IMediator mediator;

        public ResumeAttemptController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("{attemptId:guid}/{studentId:guid}")]
        public async Task<IActionResult> ResumeAttempt(Guid attemptId, Guid studentId)
        {
            //if(User.Identity?.IsAuthenticated !=true || !Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId) || Guid.Empty ==studentId)
            //{
            //    return Unauthorized();
            //}

            var response = await mediator.Send(
                 new ResumeAttemptOrchestrator(attemptId, studentId));

            if (!response.Success || response.Data is null)
            {
                return StatusCode(
                    response.StatusCode,
                    EndpointResponse.Fail(
                        response.StatusCode,
                        "Failed to resume quiz attempt",
                        response.Errors));
            }
            var data = response.Data;
            var viewModel = new ResumeAttemptResultViewModel
            {
                Outcome = data.Outcome,
                ActiveAttempt = data.ActiveAttempt == null ? null : new ResumeAttemptViewModel
                {
                    CanGoNext = data.ActiveAttempt.CanGoNext,
                    CurrentQuestion = data.ActiveAttempt.CurrentQuestion,
                    AnswerRevision = data.ActiveAttempt.AnswerRevision,
                    AttemptStartDate = data.ActiveAttempt.AttemptStartDate,
                    QuizTitle = data.ActiveAttempt.QuizTitle,
                    NavigationVersion = data.ActiveAttempt.NavigationVersion,
                    ServerTimeUtc = data.ActiveAttempt.ServerTimeUtc,
                    TotalQuestions = data.ActiveAttempt.TotalQuestions,
                    CanGoPrevious = data.ActiveAttempt.CanGoPrevious,
                    AnsweredQuestions = data.ActiveAttempt.AnsweredQuestions,
                    AttemptId = data.ActiveAttempt.AttemptId,
                    CurrentQuestionIndex = data.ActiveAttempt.CurrentQuestionIndex,
                    QuizId = data.ActiveAttempt.QuizId,
                    AttemptDeadline = data.ActiveAttempt.AttemptDeadline,
                    DurationMinutes = data.ActiveAttempt.DurationMinutes,



                },
                FinalizedAttempt = data.FinalizedAttempt == null ? null : new FinalizedAttemptViewModel
                {
                    AttemptId = data.FinalizedAttempt.AttemptId,
                    Status = data.FinalizedAttempt.Status,
                    IsPassed = data.FinalizedAttempt.IsPassed,
                    SubmittedAt = data.FinalizedAttempt.SubmittedAt,
                    QuizTitle = data.FinalizedAttempt.QuizTitle,
                    QuizId = data.FinalizedAttempt.QuizId,
                    AttemptScore = data.FinalizedAttempt.AttemptScore,




                }
            };

            return StatusCode(
            response.StatusCode,
            EndpointResponse<ResumeAttemptResultViewModel>.OK(
                viewModel,
                response.StatusCode,
                "Quiz attempt Resumed SucessFully"));

        }
    }
}
