using exam_system.Features.Attempts.ReviewAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.ReviewAttempt.Queries;

public record GetAttemptReviewQuery(Guid AttemptId, CancellationToken CancellationToken) 
    : IRequest<RequestResponse<AttemptReviewDTO>>;
