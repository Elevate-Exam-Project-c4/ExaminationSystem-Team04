using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Orchestrators;

public record AnswerQuestionOrchestrator(
    Guid AttemptId,
    Guid StudentId,
    Guid QuestionId,
    Guid? SelectedOptionId,
    int NavigationRevision,
    int AnswerRevision
) : IRequest<RequestResponse>;
