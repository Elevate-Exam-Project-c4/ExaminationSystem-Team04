using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
[Authorize(Roles = "Admin")]
public sealed class AdminUpdateDiplomaController : ControllerBase
{
    private readonly AdminUpdateDiplomaOrchestrator _orchestrator;
    private readonly IValidator<DiplomaRequestDto> _validator;

    public AdminUpdateDiplomaController(AdminUpdateDiplomaOrchestrator orchestrator, IValidator<DiplomaRequestDto> validator)
    {
        _orchestrator = orchestrator;
        _validator = validator;
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DiplomaViewModel>> Execute(Guid id, [FromBody] DiplomaRequestDto dto, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }
        var result = await _orchestrator.Execute(id, dto, ct);
        if (result.StatusCode == 404) return NotFound();
        return Ok(DiplomaViewModelMapper.ToViewModel(result.Data!));
    }
}
