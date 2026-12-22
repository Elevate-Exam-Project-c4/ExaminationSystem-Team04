using exam_system.Features.Attempts.AnswerQuestion.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Queries;

public record GetAnswerTargetQuery(Guid AttemptId, Guid QuestionId)
    : IRequest<RequestResponse<AnswerTargetDto>>;

