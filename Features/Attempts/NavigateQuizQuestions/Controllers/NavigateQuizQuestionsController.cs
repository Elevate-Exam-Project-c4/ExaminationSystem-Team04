using System.Security.Claims;
using exam_system.Features.Attempts.NavigateQuizQuestions.DTOs;
using exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;
using exam_system.Features.Attempts.NavigateQuizQuestions.ViewModels;
using exam_system.Features.Attempts.ViewCuurentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Student")]
public class NavigateQuizQuestionsController(IMediator mediator) : ControllerBase
{

    [HttpPost("{attemptId:guid}")]
    public async Task<IActionResult> Navigate(
        [FromRoute] Guid attemptId,
        [FromBody] NavigateQuizQuestionsRequestDto body,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId)
            || studentId == Guid.Empty)
            return Unauthorized();

        var response = await mediator.Send(
            new NavigateQuizQuestionsOrchestrator(
                attemptId,
                studentId,
                body.CurrentQuestionId,
                body.Direction,
                body.TargetQuestionNumber,
                body.NavigationRevision),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            return StatusCode(
                response.StatusCode,
                EndpointResponse.Fail(
                    response.StatusCode,
                    "Failed to navigate the attempt.",
                    response.Errors));
        }

        var data = response.Data;
        var viewModel = new NavigateQuizQuestionsViewModel
        {
            PositionUpdated = data.PositionUpdated,
            QuestionReadCompleted = data.QuestionReadCompleted,
            ReadError = data.ReadError,
            Question = data.Question is null ? null : ToViewModel(data.Question)
        };

        return StatusCode(
            response.StatusCode,
            EndpointResponse<NavigateQuizQuestionsViewModel>.OK(
                viewModel,
                response.StatusCode,
                data.QuestionReadCompleted
                    ? "Navigation completed successfully."
                    : "Position saved, but the question could not be read."));
    }

    private static CurrentAttemptQuestionViewModel ToViewModel(CurrentAttemptQuestionDTO q) => new()
    {
        AttemptId = q.AttemptId,
        QuizId = q.QuizId,
        QuizTitle = q.QuizTitle,
        StartDate = q.StartDate,
        Deadline = q.Deadline,
        ServerTime = q.ServerTime,
        TotalQuestions = q.TotalQuestions,
        AnsweredQuestionCount = q.AnsweredQuestionCount,
        CurrentQuestionNumber = q.CurrentQuestionNumber,
        CurrentQuestionId = q.CurrentQuestionId,
        CurrentQuestionText = q.CurrentQuestionText,
        Options = q.Options.Select(o => new AttemptQuestionOptionViewModel
        {
            Id = o.Id,
            Text = o.Text,
            OrderIndex = o.OrderIndex
        }).ToList(),
        SelectedOptionId = q.SelectedOptionId,
        HasNextQuestion = q.HasNextQuestion,
        HasPreviousQuestion = q.HasPreviousQuestion,
        NavigationRevision = q.NavigationRevision,
        AnswerRevision = q.AnswerRevision
    };
}
