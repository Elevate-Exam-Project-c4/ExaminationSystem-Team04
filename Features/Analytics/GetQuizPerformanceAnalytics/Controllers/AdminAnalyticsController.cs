using exam_system.Common.Enums;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Controllers
{
    [Route("api/[controller]")]
    //[Authorize(Roles = "UserRole.Admin.ToString()")]
    [ApiController]
    public class AdminAnalyticsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<AdminAnalyticsViewModel>>> GetAnalytics(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] Guid? diplomaId , CancellationToken ct)
        {
            var result = await mediator.Send(new GetAdminAnalyticsQuery(diplomaId, startDate, endDate), ct );

            if(!result.Success || result.Data is null)
            {
                return EndpointResponse<AdminAnalyticsViewModel>.Fail(400);

            }


            var response = new AdminAnalyticsViewModel
            {
                dailyAttemptCountVMs = result.Data!.DailyAttempts
          .Select(d => new DailyAttemptCountVM
          {
              Date = d.Date,
              Count = d.Count
          })
          .ToList(),

                quizPerformanceAnalyticsVMs = result.Data.AverageScoreByDiploma
                  .Select(q => new QuizPerformanceAnalyticsVM
                  {
                      DiplomaId = q.DiplomaId,
                      DiplomaName = q.DiplomaName,
                      AverageScore = q.AverageScore,
                      AttemptCount = q.AttemptCount
                  })
                  .ToList()
                    };

            


            return EndpointResponse<AdminAnalyticsViewModel>.OK(response,200);

        }
    }
}
