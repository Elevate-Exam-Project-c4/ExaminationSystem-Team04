using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Commands;


public record NavigateAttemptCommand(
    Guid AttemptId,
    Guid StudentId,
    Guid CurrentQuestionId,
    NavigationDirection Direction,
    int? TargetQuestionNumber,
    int NavigationRevision
) : IRequest<RequestResponse>;
