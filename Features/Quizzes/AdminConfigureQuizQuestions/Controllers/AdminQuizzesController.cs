using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Controllers;

[Route("api/admin/quizzes")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminQuizzesController(IMediator _mediator) : ControllerBase
{

    [HttpPut("{quizId:guid}/questions")]
    public async Task<IActionResult> ConfigureQuestions(
        [FromRoute] Guid quizId,
        [FromBody] ConfigureQuizQuestionsRequestDto body,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ConfigureQuizQuestionsWorkflowRequest(quizId, body.Questions),
            cancellationToken);

        var response = result.Success
            ? EndpointResponse<ConfigureQuizQuestionsResponseDto>.OK(result.Data!, result.StatusCode)
            : EndpointResponse<ConfigureQuizQuestionsResponseDto>.Fail(result.StatusCode, errors: result.Errors);

        return StatusCode(response.StatusCode, response);
    }
}