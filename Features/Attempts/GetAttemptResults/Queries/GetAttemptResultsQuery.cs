using exam_system.Features.Attempts.GetAttemptResults.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptResults.Queries;

public record GetAttemptResultsQuery(Guid AttemptId)
    : IRequest<RequestResponse<AttemptResultDTO>>;