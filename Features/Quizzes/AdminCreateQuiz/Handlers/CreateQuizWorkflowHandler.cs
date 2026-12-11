using exam_system.Features.Diplomas.Queries;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers;

public sealed class CreateQuizWorkflowHandler : IRequestHandler<CreateQuizWorkflowCommand, RequestResponse<Guid>>
{
    private readonly ISender _sender;

    public CreateQuizWorkflowHandler(ISender sender)
    {
        _sender = sender;
    }

    public async Task<RequestResponse<Guid>> Handle(
        CreateQuizWorkflowCommand request,
        CancellationToken cancellationToken)
    {
        var diplomaExists = await _sender.Send(
            new GetActiveDiplomaQuery(request.Command.DiplomaId),
            cancellationToken);
        if (!diplomaExists)
        {
            return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]>
            {
                ["Diploma"] = ["Diploma not found."]
            });
        }

        return await _sender.Send(request.Command, cancellationToken);
    }
}
