using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.Queries;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers;

public sealed class CreateQuizHandler : IRequestHandler<CreateQuizCommand, RequestResponse<Guid>>
{
    private readonly ISender _sender;
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateQuizHandler(
        ISender sender,
        IGenericRepository<Quiz, Guid> quizRepository,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<Guid>> Handle(CreateQuizCommand create, CancellationToken cancellationToken)
    {
        var diplomaExists = await _sender.Send(new GetActiveDiplomaQuery(create.DiplomaId), cancellationToken);
        if (!diplomaExists)
        {
            return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]>
            {
                ["Diploma"] = ["Diploma not found."]
            });
        }

        var now = DateTime.UtcNow;
        var quiz = new Quiz
        {
            Id = Guid.NewGuid(),
            DiplomaId = create.DiplomaId,
            Title = create.Title.Trim(),
            Instructions = string.IsNullOrWhiteSpace(create.Instructions) ? null : create.Instructions.Trim(),
            StartDate = create.StartDate.UtcDateTime,
            EndDate = create.EndDate.UtcDateTime,
            DurationMintues = create.DurationMinutes,
            PassScore = create.PassScore,
            MaxAttempts = create.MaxAttempts,
            Status = QuizStatus.draft,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _quizRepository.AddAsync(quiz);
        var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);
        return saved > 0
            ? RequestResponse<Guid>.OK(quiz.Id, 201)
            : RequestResponse<Guid>.Fail(400, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Failed to create quiz."]
            });
    }
}
