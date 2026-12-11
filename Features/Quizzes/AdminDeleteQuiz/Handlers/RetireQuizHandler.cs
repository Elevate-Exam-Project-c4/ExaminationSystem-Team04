using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers;

public sealed class RetireQuizHandler : IRequestHandler<RetireQuizCommand, RequestResponse>
{
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RetireQuizHandler(IGenericRepository<Quiz, Guid> quizRepository, IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse> Handle(RetireQuizCommand request, CancellationToken cancellationToken)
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

        _quizRepository.SoftDelete(quiz);
        var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);
        return saved > 0
            ? RequestResponse.OK()
            : RequestResponse.Fail(400, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Failed to delete quiz."]
            });
    }
}
