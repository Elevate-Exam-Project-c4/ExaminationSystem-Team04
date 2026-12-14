using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptHistory.Queries;

public record GetAttemptQuery(int pageIndex = 1 , int pageSize = 10)
    : IRequest<RequestResponse<PaginatedResult<GetAttemptDTO>>>;
