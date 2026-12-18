using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Controllers;

[Route("api/quizzes")]
[ApiController]
[Authorize(Roles = "Admin")]
public class QuizReadinessController : ControllerBase
{
    private readonly IMediator _mediator;

    public QuizReadinessController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/quizzes/{quizId}/readiness

    [HttpGet("{quizId:guid}/readiness")]
    public async Task<IActionResult> GetQuizReadiness(
        [FromRoute] Guid quizId)
    {
        var query = new GetQuizReadinessQuery(quizId);

        var result = await _mediator.Send(query);

        return StatusCode(result.StatusCode, result);
    }
}