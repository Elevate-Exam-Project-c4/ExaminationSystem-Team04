using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;
using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

public class GetAdminAnalyticsQueryHandler(IGenericRepository<QuizAttempt, Guid> repository
   ,IMemoryCache cache )
    : IRequestHandler<GetAdminAnalyticsQuery, RequestResponse<AdminAnalyticsDTO>>
{
    public async Task<RequestResponse<AdminAnalyticsDTO>> Handle(GetAdminAnalyticsQuery request, CancellationToken cancellationToken)
    {
        var start = request.StartDate.Date;
        var endExclusive = request.EndDate.Date.AddDays(1);

        var cacheKey = $"admin-analytics:{start:yyyy-MM-dd}:{endExclusive:yyyy-MM-dd}:{request.DiplomaID?.ToString() ?? "all"}";

        if (cache.TryGetValue(cacheKey, out AdminAnalyticsDTO? cached) && cached is not null)
        {
            return RequestResponse<AdminAnalyticsDTO>.OK(cached, 200);
        }

        var attempts = repository.GetAll()
                       .Where(a => !a.IsDeleted);

        // SubmittedAt
        var finalizedQuery = attempts
            .Where(x => (x.Status == QuizAttemptStatus.Submitted 
                     || x.Status == QuizAttemptStatus.TimeOut)
                     && x.SubmittedAt >= start
                     && x.SubmittedAt < endExclusive);

        if (request.DiplomaID.HasValue)
        {
            finalizedQuery = finalizedQuery
                .Where(x => x.Quiz.DiplomaId == request.DiplomaID);
        }

        var averageScores = await finalizedQuery
            .GroupBy(x => new { x.Quiz.DiplomaId, x.Quiz.Diploma.Title })
            .Select(g => new QuizPerformanceAnalyticsDTO
            {
                DiplomaId = g.Key.DiplomaId,
                DiplomaName = g.Key.Title,
                AverageScore = g.Average(a => a.AttemptScore),
                AttemptCount = g.Count()
            })
            .ToListAsync(cancellationToken);

        //  AttemptStartDate
        var dailyQuery = attempts
            .Where(x => x.AttemptStartDate >= start
                     && x.AttemptStartDate < endExclusive);

        if (request.DiplomaID.HasValue)
        {
            dailyQuery = dailyQuery
                .Where(x => x.Quiz.DiplomaId == request.DiplomaID);
        }

        var dailyCounts = await dailyQuery
            .GroupBy(x => x.AttemptStartDate.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        // ملء الأيام الفاضية بصفر
        var countsByDate = dailyCounts.ToDictionary(x => x.Date, x => x.Count);

        var dailyAttempts = new List<DailyAttemptCountDto>();
        for (var day = start; day < endExclusive; day = day.AddDays(1))
        {
            dailyAttempts.Add(new DailyAttemptCountDto
            {
                Date = day,
                Count = countsByDate.TryGetValue(day, out var count) ? count : 0
            });
        }


        var response = new AdminAnalyticsDTO
        {
            AverageScoreByDiploma = averageScores,
            DailyAttempts = dailyAttempts
        };

        cache.Set(cacheKey , response,TimeSpan.FromMinutes(10));



        return RequestResponse<AdminAnalyticsDTO>.OK(response, 200);

    }
}