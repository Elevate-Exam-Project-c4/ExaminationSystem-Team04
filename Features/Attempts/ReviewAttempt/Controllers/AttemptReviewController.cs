using exam_system.Features.Attempts.ReviewAttempt.Queries;
using exam_system.Features.Attempts.ReviewAttempt.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Attempts.ReviewAttempt.Controllers;

[Route("api/[controller]")]
[ApiController]

public class AttemptReviewController :ControllerBase
{
    private readonly IMediator mediator;

    public AttemptReviewController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet("{attemptId:guid}")]
    public async Task<ActionResult<EndpointResponse<AttemptReviewViewModel>> >
        GetAttemptReview(Guid attemptId,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new GetAttemptReviewQuery(attemptId,cancellationToken));
       
        if (!response.Success || response.Data is null)
        {
            return StatusCode(
                response.StatusCode,
                  EndpointResponse<AttemptReviewViewModel>.Fail(
                    response.StatusCode,
                    "Failed to review quiz attempt",
                    response.Errors));
        }

        var vm = new AttemptReviewViewModel
        {
            AnsweredCount = response.Data.AnsweredCount,
            UnAsweredCount = response.Data.UnAsweredCount,
            TotalQuestions = response.Data.TotalQuestions,
            ReviewQuestion = response.Data.ReviewQuestion.
            Select(x => new ReviewQuestionViewModel
            {
                Position = x.Position,
                IsAnswered = x.IsAnswered,
            }).ToList(),
        };

        return StatusCode(response.StatusCode,
            EndpointResponse<AttemptReviewViewModel>.OK(vm, 200));
    }
}
