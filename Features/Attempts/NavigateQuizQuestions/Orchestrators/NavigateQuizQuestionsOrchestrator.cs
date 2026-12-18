using exam_system.Features.Attempts.NavigateQuizQuestions.DTOs;
using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;

public record NavigateQuizQuestionsOrchestrator(
    Guid AttemptId,
    Guid StudentId,
    Guid CurrentQuestionId,
    NavigationDirection Direction,
    int? TargetQuestionNumber,
    int NavigationRevision
) : IRequest<RequestResponse<NavigateQuizQuestionsResultDto>>;
