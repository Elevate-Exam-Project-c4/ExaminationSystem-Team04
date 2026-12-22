using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Attempts.GetAttemptResults.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.GetAttemptResults.Controllers;

[ApiController]
[Route("api/attempts/{attemptId:guid}/results")]
public class AttemptResultsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<EndpointResponse<AttemptResultViewModel>>> GetResults(
        Guid attemptId, CancellationToken ct)
    {
        var response = await mediator.Send(new GetAttemptResultsQuery(attemptId), ct);

        if (!response.Success || response.Data is null)
        {
            return StatusCode(
                response.StatusCode,
                EndpointResponse<AttemptResultViewModel>.Fail(
                    response.StatusCode,
                    "Failed to load attempt results",
                    response.Errors));
        }

        var data = response.Data;

        var vm = new AttemptResultViewModel
        {
            Score = data.Score,
            BestScore = data.BestScore,
            IsSuccess = data.IsSuccess,
            ReviewReleaseAt = data.ReviewReleaseAt,
            Questions = data.resultQuestions.Select(q => new ResultQuestionViewModel
            {
                QuestionText = q.QuestionText,
                Explanation = q.Explanation,
                IsCorrect = q.IsCorrect,
                Options = q.resultOptions.Select(o => new ResultOptionViewModel
                {
                    OptionText = o.OptionText,
                    IsCorrect = o.IsCorrect,
                    IsSelected = o.IsSelected
                }).ToList()
            }).ToList()
        };

        return StatusCode(200, EndpointResponse<AttemptResultViewModel>.OK(vm, 200));
    }
}