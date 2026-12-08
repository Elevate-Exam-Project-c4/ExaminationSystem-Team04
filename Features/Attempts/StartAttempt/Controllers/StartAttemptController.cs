using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.StartAttempt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles ="Student")]
    public class StartAttemptController : ControllerBase
    {
        private readonly IMediator mediator;

        public StartAttemptController(IMediator mediator )
        {
            this.mediator = mediator;
        }
        //Note: std id is temporary

        //api/StartAttempt/quizId/StudentId

        [HttpPost("{quizId:guid}/{studentId:guid}")]
        public async Task<IActionResult> StartQuiz(Guid quizId , Guid studentId)
        {
            var response = await mediator.Send(new StartQuizAttemptOrchestrator(quizId , studentId));
            if(!response.Success )
            {
                return StatusCode(response.StatusCode, EndpointResponse.Fail(response.StatusCode, "Failed to start a quiz attempt", response.Errors));
            }
            return StatusCode(response.StatusCode, EndpointResponse<Guid>.OK(response.Data,response.StatusCode,"Quiz Attempt Start Sucessfully"));

        }

    }
}
