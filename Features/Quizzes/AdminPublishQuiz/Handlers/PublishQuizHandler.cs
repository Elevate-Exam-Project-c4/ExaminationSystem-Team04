using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizHandler : IRequestHandler<PublishQuizCommand, RequestResponse>
{
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizHandler(IGenericRepository<Quiz, Guid> quizRepository, IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse> Handle(PublishQuizCommand request, CancellationToken cancellationToken)
    {
        var quiz = await _quizRepository.GetAll()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(item => item.Id == request.QuizId && item.DiplomaId == request.DiplomaId &&
                !item.IsDeleted && !item.Diploma.IsDeleted, cancellationToken);

        if (quiz is null)
        {
            return RequestResponse.Fail(404, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Quiz not found."]
            });
        }

        if (quiz.Status == QuizStatus.published)
            return RequestResponse.OK();

        var now = DateTime.UtcNow;
        quiz.Status = QuizStatus.published;
        quiz.PublishedAt = now;
        quiz.UpdatedAt = now;
        _quizRepository.Update(quiz);

        var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);
        return saved > 0
            ? RequestResponse.OK()
            : RequestResponse.Fail(400, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Failed to publish quiz."]
            });
    }
}
