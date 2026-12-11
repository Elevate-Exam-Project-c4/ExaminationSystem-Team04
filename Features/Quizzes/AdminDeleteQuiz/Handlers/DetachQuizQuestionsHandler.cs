using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers;

public sealed class DetachQuizQuestionsHandler : IRequestHandler<DetachQuizQuestionsCommand, RequestResponse>
{
    private readonly IGenericRepository<QuizQuestion, Guid> _membershipRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DetachQuizQuestionsHandler(
        IGenericRepository<QuizQuestion, Guid> membershipRepository,
        IUnitOfWork unitOfWork)
    {
        _membershipRepository = membershipRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse> Handle(
        DetachQuizQuestionsCommand request,
        CancellationToken cancellationToken)
    {
        var memberships = await _membershipRepository.GetAll()
            .IgnoreQueryFilters()
            .Where(membership => membership.QuizId == request.QuizId &&
                membership.Quiz.DiplomaId == request.DiplomaId &&
                !membership.IsDeleted && !membership.Quiz.IsDeleted && !membership.Quiz.Diploma.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var membership in memberships)
            _membershipRepository.SoftDelete(membership);

        if (memberships.Count == 0)
            return RequestResponse.OK();

        var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);
        return saved > 0
            ? RequestResponse.OK()
            : RequestResponse.Fail(400, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Failed to detach quiz questions."]
            });
    }
}
