using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Diplomas;

[ApiController]
[Route("api/admin/diplomas")]
[Authorize(Roles = "Admin")]
public sealed class AdminCreateDiplomaController : ControllerBase
{
    private readonly AdminCreateDiplomaOrchestrator _orchestrator;
    private readonly IValidator<DiplomaRequestDto> _validator;

    public AdminCreateDiplomaController(AdminCreateDiplomaOrchestrator orchestrator, IValidator<DiplomaRequestDto> validator)
    {
        _orchestrator = orchestrator;
        _validator = validator;
    }

    [HttpPost]
    public async Task<ActionResult<DiplomaViewModel>> Execute([FromBody] DiplomaRequestDto dto, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }
        var result = await _orchestrator.Execute(dto, ct);
        var viewModel = DiplomaViewModelMapper.ToViewModel(result.Data!);
        return CreatedAtRoute("GetDiplomaById", new { id = viewModel.Id }, viewModel);
    }
}
