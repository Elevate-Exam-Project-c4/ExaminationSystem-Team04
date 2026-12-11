using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Commands;

public record SaveAttemptAnswerCommand(
    Guid AttemptId,
    Guid StudentId,
    Guid QuestionId,
    int QuestionOrderIndex,
    Guid? SelectedOptionId,
    int NavigationRevision,
    int AnswerRevision
) : IRequest<RequestResponse>;

