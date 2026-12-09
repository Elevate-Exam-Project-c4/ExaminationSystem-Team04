using Azure;
using exam_system.Common.Enums;
using exam_system.Features.Analytics.AdminGetAttemptDetail.Queries;
using exam_system.Features.Analytics.AdminGetAttemptDetail.ViewModels;
using exam_system.Features.Attempts.GetAttemptHistory.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.AdminGetAttemptDetail.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminAttemptsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<AdminAttemptListItemViewModel>>>>
            Browse(
            Guid? QuizId, Guid? StudentId, QuizAttemptStatus? QuizAttemptStatus
    , SortDirection SortDirection, int PageIndex = 1, int PageSize = 10, CancellationToken cancellationToken = default)
        {
            var result = await mediator.Send
                (new AdminBrowseAttemptsQuery(QuizId, StudentId, QuizAttemptStatus,SortDirection, PageIndex, PageSize), cancellationToken);

            if (result.Data is null || !result.IsSuccess)
                return StatusCode(result.StatusCode, EndpointResponse.Fail(result.StatusCode,
                    "Failed to load attempt details", result.Errors));

            var dto  = result.Data;

            var reponse = new PaginatedResult<AdminAttemptListItemViewModel>
            {
                Items = dto.Items.Select(x => new AdminAttemptListItemViewModel
                {
                    AttemptId = x.AttemptId,
                    AttemptStartDate = x.AttemptStartDate,
                    IsPassed = x.IsPassed,
                    QuizId = x.QuizId,
                    QuizTitle = x.QuizTitle,
                    Score = x.Score,
                    Status = x.Status,
                    StudentId = x.StudentId,
                    StudentName = x.StudentName,
                    SubmittedAt = x.SubmittedAt,

                }).ToList(),
                PageIndex = dto.PageIndex,
                PageSize = dto.PageSize,
                TotalCount = dto.TotalCount
             };

            return StatusCode(result.StatusCode,
  EndpointResponse<PaginatedResult<AdminAttemptListItemViewModel>>.OK(
      reponse, 200, "Student attempts returned successfully"));
        }
    }
}
