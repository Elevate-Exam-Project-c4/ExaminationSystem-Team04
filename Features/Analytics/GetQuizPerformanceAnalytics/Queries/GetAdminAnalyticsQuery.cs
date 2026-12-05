using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;

public record GetAdminAnalyticsQuery(Guid? DiplomaID, DateTime StartDate, DateTime EndDate)
    : IRequest<RequestResponse<AdminAnalyticsDTO>>; 
