using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminSettings.Controllers;

[ApiController]
[Route("api/admin/diplomas/{diplomaId:guid}/quizzes")]
public sealed class QuizSettingsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IValidator<CreateQuizCommand> _createValidator;
    private readonly IValidator<UpdateQuizCommand> _updateValidator;

    public QuizSettingsController(
        ISender sender,
        IValidator<CreateQuizCommand> createValidator,
        IValidator<UpdateQuizCommand> updateValidator)
    {
        _sender = sender;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid diplomaId,
        [FromBody] QuizSettingsRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateQuizCommand(
            diplomaId,
            request.Title,
            request.Instructions,
            request.StartDate,
            request.EndDate,
            request.DurationMinutes,
            request.PassScore,
            request.MaxAttempts);

        var validation = await _createValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(EndpointResponse.Fail(400, "Quiz settings are invalid.", ToErrors(validation)));

        var result = await _sender.Send(new CreateQuizWorkflowCommand(command), cancellationToken);
        if (!result.Success)
            return StatusCode(result.StatusCode, EndpointResponse.Fail(result.StatusCode, "Failed to create quiz.", result.Errors));

        return CreatedAtAction(
            nameof(Get),
            new { diplomaId, quizId = result.Data },
            EndpointResponse<Guid>.OK(result.Data, 201, "Quiz created successfully."));
    }

    [HttpGet("{quizId:guid}")]
    public async Task<IActionResult> Get(Guid diplomaId, Guid quizId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetQuizDetailQuery(diplomaId, quizId), cancellationToken);
        if (!result.Success || result.Data is null)
            return StatusCode(result.StatusCode, EndpointResponse.Fail(result.StatusCode, "Failed to load quiz settings.", result.Errors));

        return Ok(EndpointResponse<QuizSettingsDto>.OK(result.Data, 200, "Quiz settings loaded successfully."));
    }

    [HttpPut("{quizId:guid}")]
    public async Task<IActionResult> Update(
        Guid diplomaId,
        Guid quizId,
        [FromBody] QuizSettingsRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateQuizCommand(
            diplomaId,
            quizId,
            request.Title,
            request.Instructions,
            request.StartDate,
            request.EndDate,
            request.DurationMinutes,
            request.PassScore,
            request.MaxAttempts);

        var validation = await _updateValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(EndpointResponse.Fail(400, "Quiz settings are invalid.", ToErrors(validation)));

        var result = await _sender.Send(command, cancellationToken);
        if (!result.Success)
            return StatusCode(result.StatusCode, EndpointResponse.Fail(result.StatusCode, "Failed to update quiz.", result.Errors));

        return StatusCode(result.StatusCode, EndpointResponse.OK(result.StatusCode, "Quiz settings updated successfully."));
    }

    [HttpPost("{quizId:guid}/publish")]
    public Task<IActionResult> Publish(Guid diplomaId, Guid quizId, CancellationToken cancellationToken) =>
        SendAction(new PublishQuizWorkflowCommand(diplomaId, quizId), "Quiz published successfully.", cancellationToken);

    [HttpPost("{quizId:guid}/unpublish")]
    public Task<IActionResult> Unpublish(Guid diplomaId, Guid quizId, CancellationToken cancellationToken) =>
        SendAction(new UnpublishQuizWorkflowCommand(diplomaId, quizId), "Quiz unpublished successfully.", cancellationToken);

    [HttpDelete("{quizId:guid}")]
    public Task<IActionResult> Delete(Guid diplomaId, Guid quizId, CancellationToken cancellationToken) =>
        SendAction(new DeleteQuizCommand(diplomaId, quizId), "Quiz deleted successfully.", cancellationToken);

    private async Task<IActionResult> SendAction(
        IRequest<RequestResponse> command,
        string successMessage,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        if (!result.Success)
            return StatusCode(result.StatusCode, EndpointResponse.Fail(result.StatusCode, "Quiz action failed.", result.Errors));

        return StatusCode(result.StatusCode, EndpointResponse.OK(result.StatusCode, successMessage));
    }

    private static IDictionary<string, string[]> ToErrors(FluentValidation.Results.ValidationResult validation) =>
        validation.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
}
