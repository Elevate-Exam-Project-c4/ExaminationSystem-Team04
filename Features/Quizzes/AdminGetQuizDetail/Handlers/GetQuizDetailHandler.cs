using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Handlers;

public sealed class GetQuizDetailHandler : IRequestHandler<GetQuizDetailQuery, RequestResponse<QuizSettingsDto>>
{
    private readonly ISender _sender;
    private readonly IGenericRepository<Quiz, Guid> _quizRepository;

    public GetQuizDetailHandler(ISender sender, IGenericRepository<Quiz, Guid> quizRepository)
    {
        _sender = sender;
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<QuizSettingsDto>> Handle(GetQuizDetailQuery query, CancellationToken cancellationToken)
    {
        var diplomaExists = await _sender.Send(new GetActiveDiplomaQuery(query.DiplomaId), cancellationToken);
        if (!diplomaExists)
        {
            return RequestResponse<QuizSettingsDto>.Fail(404, new Dictionary<string, string[]>
            {
                ["Diploma"] = ["Diploma not found."]
            });
        }

        var settings = await _quizRepository.GetAll()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(quiz => quiz.Id == query.QuizId && quiz.DiplomaId == query.DiplomaId &&
                !quiz.IsDeleted && !quiz.Diploma.IsDeleted)
            .Select(quiz => new QuizSettingsDto(
                quiz.Id,
                quiz.DiplomaId,
                quiz.Title,
                quiz.Instructions,
                quiz.StartDate,
                quiz.EndDate,
                quiz.DurationMintues,
                quiz.PassScore,
                quiz.MaxAttempts,
                quiz.Status,
                quiz.QuizAttempts.Any(),
                quiz.CreatedAt,
                quiz.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (settings is null)
        {
            return RequestResponse<QuizSettingsDto>.Fail(404, new Dictionary<string, string[]>
            {
                ["Quiz"] = ["Quiz not found."]
            });
        }

        return RequestResponse<QuizSettingsDto>.OK(settings);
    }
}
