using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace exam_system.Features.Attempts.StartAttempt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
     //[Authorize(Roles ="Student")] // Restore when authentication is configured.
    public class StartAttemptController : ControllerBase
    {
        private readonly IMediator mediator;

        public StartAttemptController(IMediator mediator )
        {
            this.mediator = mediator;
        }
        [HttpPost("{quizId:guid}/{studentId:guid}")]
        public async Task<IActionResult> StartQuiz(Guid quizId,Guid studentId, CancellationToken cancellationToken)
        {
            //if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId) || studentId == Guid.Empty)
            //    return Unauthorized();

            var response = await mediator.Send(new StartQuizAttemptOrchestrator(quizId, studentId), cancellationToken);
            if(!response.Success )
            {
                return StatusCode(response.StatusCode, EndpointResponse.Fail(response.StatusCode, "Failed to start a quiz attempt", response.Errors));
            }
            return StatusCode(response.StatusCode, EndpointResponse<Guid>.OK(response.Data,response.StatusCode,"Quiz Attempt Start Sucessfully"));

        }

    }
}
