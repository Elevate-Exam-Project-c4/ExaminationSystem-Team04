using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using exam_system.Features.Attempts.GetAttemptHistory.ViewModels;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace exam_system.Features.Attempts.GetAttemptHistory.Controllers
{
    [ApiController]
    [Authorize(Roles = "Student")]
    [Route("api/students/me/[controller]")]
    public class AttemptsController(IMediator mediator) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> GetHistory([FromQuery] ToGetAttemptViewModel vm,CancellationToken ct)
        {
            var result = await mediator.Send(new GetAttemptQuery(vm.PageIndex, vm.PageSize) , ct);

            if (result.Data is null || !result.IsSuccess)
                return StatusCode(result.StatusCode, EndpointResponse.Fail(result.StatusCode,
                    "Failed to load attempt history", result.Errors));


            var dto = result.Data;

            var response = new PaginatedResult<GetAttemptViewModel>
            {
                Items = dto.Items.Select(x => new GetAttemptViewModel
                {
                    AttemptId = x.AttemptId,
                    QuizId = x.QuizId,
                    QuizTitleSnapShot = x.QuizTitleSnapShot,
                    DiplomaId = x.DiplomaId,
                    TitelDiploma = x.TitelDiploma,
                    Status = x.Status,
                    AttemptStartDate = x.AttemptStartDate,
                    AttemptDeadline = x.AttemptDeadline,
                    SubmittedAt = x.SubmittedAt,
                    AttemptScore = x.AttemptScore,
                    IsPassed = x.IsPassed,
                    BestScore = x.BestScore,
                    CanResume = x.CanResume,
                    CanReview = x.CanReview,
                    ReviewReleaseAt = x.ReviewReleaseAt,
                  
                }).ToList(),
                PageIndex = dto.PageIndex,
                PageSize = dto.PageSize,
                TotalCount = dto.TotalCount
            };

            return StatusCode(result.StatusCode,
     EndpointResponse<PaginatedResult<GetAttemptViewModel>>.OK(
         response, 200, "Student attempts returned successfully"));


        }
    }
}
