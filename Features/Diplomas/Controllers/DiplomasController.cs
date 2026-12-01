using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api")]
public sealed class DiplomasController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<DiplomaDto> _validator;

    public DiplomasController(IMediator mediator, IValidator<DiplomaDto> validator)
    {
        _mediator = mediator;
        _validator = validator;
    }

    [HttpGet("admin/diplomas")]
    // [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<DiplomaViewModel>>> GetAll(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetAllDiplomasQuery(), ct));
    }

    [HttpGet("admin/diplomas/{id:guid}", Name = "GetDiplomaById")]
    // [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DiplomaViewModel>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetDiplomaByIdQuery(id), ct);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost("admin/diplomas")]
    // [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DiplomaViewModel>> Create([FromBody] DiplomaDto dto, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }
        var result = await _mediator.Send(new CreateDiplomaCommand(dto), ct);
        return CreatedAtRoute("GetDiplomaById", new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("admin/diplomas/{id:guid}")]
    // [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DiplomaViewModel>> Update(Guid id, [FromBody] DiplomaDto dto, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }
        var result = await _mediator.Send(new UpdateDiplomaCommand(id, dto), ct);
        if (result.StatusCode == 404) return NotFound();
        return Ok(result.Data);
    }

    [HttpDelete("admin/diplomas/{id:guid}")]
    // [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteDiplomaCommand(id), ct);
        if (result.StatusCode == 404) return NotFound();
        if (result.StatusCode == 409) return Conflict(new { message = result.Message });
        return NoContent();
    }

    [HttpGet("diplomas")]
    // [Authorize]
    public async Task<ActionResult<List<DiplomaViewModel>>> Browse(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new BrowseDiplomasQuery(), ct));
    }

    [HttpGet("diplomas/{id:guid}")]
    // [Authorize]
    public async Task<ActionResult<DiplomaViewModel>> Get(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetDiplomaQuery(id), ct);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("diplomas/{id:guid}/quizzes")]
    // [Authorize]
    public async Task<ActionResult<List<StudentQuizViewModel>>> Quizzes(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetDiplomaQuizzesQuery(id), ct);
        if (result is null) return NotFound();
        return Ok(result);
    }
}
