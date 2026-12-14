using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Analytics.AdminDashboard.Queries;

public sealed record GetOverallPassRateQuery() : IRequest<RequestResponse<decimal>>;
