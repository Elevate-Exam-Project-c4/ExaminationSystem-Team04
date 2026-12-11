using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizWorkflowHandler : IRequestHandler<PublishQuizWorkflowCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizWorkflowHandler(
        ISender sender,
        IGenericRepository<Quiz, Guid> quizRepository,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(PublishQuizWorkflowCommand request, CancellationToken cancellationToken) =>
        _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var quizStatus = await _quizRepository.GetAll()
                .IgnoreQueryFilters()
                .Where(quiz => quiz.Id == request.QuizId && quiz.DiplomaId == request.DiplomaId &&
                    !quiz.IsDeleted && !quiz.Diploma.IsDeleted)
                .Select(quiz => (QuizStatus?)quiz.Status)
                .FirstOrDefaultAsync(ct);

            if (quizStatus is null)
            {
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Quiz not found."]
                });
            }

            if (quizStatus == QuizStatus.published)
                return await _sender.Send(new PublishQuizCommand(request.DiplomaId, request.QuizId), ct);

            // TODO(EXAM-16): Replace this controlled rejection with the shared readiness query and its checklist result.
            return RequestResponse.Fail(409, new Dictionary<string, string[]>
            {
                ["Quiz.Readiness"] = ["Publishing is unavailable until the EXAM-16 readiness checklist is integrated."]
            });
        }, cancellationToken);
}
