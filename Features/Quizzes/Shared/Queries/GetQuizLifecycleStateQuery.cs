using exam_system.Features.Quizzes.Shared.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.Shared.Queries;

public sealed record GetQuizLifecycleStateQuery(Guid DiplomaId, Guid QuizId)
    : IRequest<RequestResponse<QuizLifecycleStateDto>>;
