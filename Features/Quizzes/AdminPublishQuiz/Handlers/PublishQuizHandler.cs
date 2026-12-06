using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.Queries;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizHandler : IRequestHandler<PublishQuizCommand, RequestResponse>
{
    private readonly ISender _sender;
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizHandler(
        ISender sender,
        IGenericRepository<Quiz, Guid> quizRepository,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<RequestResponse> Handle(PublishQuizCommand request, CancellationToken cancellationToken) =>
        _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var diplomaExists = await _sender.Send(new GetActiveDiplomaQuery(request.DiplomaId), ct);
            if (!diplomaExists)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["Diploma"] = ["Diploma not found."]
                });

            var quiz = await _quizRepository.GetAll()
                .IgnoreQueryFilters()
                .Include(item => item.QuizQuestions.Where(membership => !membership.IsDeleted))
                    .ThenInclude(membership => membership.Question)
                        .ThenInclude(question => question.QuestionOptions.Where(option => !option.IsDeleted))
                            .ThenInclude(option => option.Option)
                .FirstOrDefaultAsync(item => item.Id == request.QuizId &&
                    item.DiplomaId == request.DiplomaId && !item.IsDeleted && !item.Diploma.IsDeleted, ct);

            if (quiz is null)
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Quiz not found."]
                });

            if (quiz.Status == QuizStatus.published)
                return RequestResponse.OK();

            var failures = QuizReadiness.GetFailures(quiz);
            if (failures.Count > 0)
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    ["Quiz.Readiness"] = failures.ToArray()
                });

            quiz.Status = QuizStatus.published;
            quiz.PublishedAt = DateTime.UtcNow;
            quiz.UpdatedAt = DateTime.UtcNow;
            _quizRepository.Update(quiz);

            var saved = await _unitOfWork.SaveChangesAsync(ct);
            return saved > 0
                ? RequestResponse.OK()
                : RequestResponse.Fail(400, new Dictionary<string, string[]>
                {
                    ["Quiz"] = ["Failed to publish quiz."]
                });
        }, cancellationToken);
}
