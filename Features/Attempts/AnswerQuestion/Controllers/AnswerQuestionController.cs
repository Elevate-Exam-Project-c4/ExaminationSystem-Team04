using exam_system.Features.Attempts.AnswerQuestion.DTOs;
using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.AnswerQuestion.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Student")]
public class AnswerQuestionController(IMediator mediator) : ControllerBase
{

    [HttpPut("{attemptId:guid}/{studentId:guid}")]
    public async Task<IActionResult> AnswerQuestion(
        [FromRoute] Guid attemptId,
        [FromRoute] Guid studentId,
        [FromBody] AnswerQuestionRequestDto body,
        CancellationToken cancellationToken)
    {
        var response = await mediator.Send(
            new AnswerQuestionOrchestrator(
                attemptId,
                studentId,
                body.QuestionId,
                body.SelectedOptionId,
                body.NavigationRevision,
                body.AnswerRevision),
            cancellationToken);

        if (!response.Success)
        {
            return StatusCode(
                response.StatusCode,
                EndpointResponse.Fail(
                    response.StatusCode,
                    "Failed to save the answer.",
                    response.Errors));
        }

        return NoContent();
    }
}
