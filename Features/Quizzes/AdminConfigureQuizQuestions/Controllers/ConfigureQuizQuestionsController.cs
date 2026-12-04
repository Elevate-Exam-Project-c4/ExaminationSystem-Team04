
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Controllers
{
    [ApiController]
    [Route("api/admin/quizzes")]
    public class ConfigureQuizQuestionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConfigureQuizQuestionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPut("{quizId:guid}/questions")]
        public async Task<IActionResult> ConfigureQuestions(
            Guid quizId,
            [FromBody] ConfigureQuizQuestionsRequest request,
            CancellationToken cancellationToken)
        {
            var command = new ConfigureQuizQuestionsCommand(
                quizId,
                request.Questions);

            var result = await _mediator.Send(
                command,
                cancellationToken);

            return StatusCode(result.StatusCode, result);
        }
    }
}

