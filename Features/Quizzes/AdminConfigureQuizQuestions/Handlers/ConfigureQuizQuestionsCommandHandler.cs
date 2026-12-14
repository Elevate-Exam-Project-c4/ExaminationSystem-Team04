using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers;

public class ConfigureQuizQuestionsCommandHandler(
    IQuizQuestionRepository quizQuestionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfigureQuizQuestionsCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        ConfigureQuizQuestionsCommand request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync();

        var quiz = await quizQuestionRepository
            .GetQuizForConfigurationAsync(request.QuizId, cancellationToken);

        if (quiz is null)
            return Fail(404, "quizId", "Quiz was not found.");

        if (quiz.Status != QuizStatus.draft)
            return Fail(409, "quizId", "Only a draft quiz can be configured.");

        if (await quizQuestionRepository.HasAnyAttemptsAsync(request.QuizId, cancellationToken))
            return Fail(409, "quizId", "The quiz already has attempts and is locked.");

        var requestedQuestionIds = request.Questions
            .Select(q => q.QuestionId)
            .Distinct()
            .ToList();

        var activeQuestionsCount = await quizQuestionRepository
            .CountActiveQuestionsByIdsAsync(requestedQuestionIds, cancellationToken);

        if (activeQuestionsCount != requestedQuestionIds.Count)
            return Fail(400, "questions", "One or more questions do not exist or are deleted.");

        var links = await quizQuestionRepository
            .GetQuizQuestionLinksAsync(request.QuizId, cancellationToken);

        var activeLinks = links.Where(link => !link.IsDeleted).ToList();

        var maxExistingIndex = activeLinks
            .Select(link => link.OrderIndex)
            .DefaultIfEmpty(-1)
            .Max();

        var maxRequestedIndex = request.Questions
            .Select(q => q.OrderIndex)
            .DefaultIfEmpty(-1)
            .Max();

        var temporaryIndex = Math.Max(maxExistingIndex, maxRequestedIndex) + 1;

        if ((long)temporaryIndex + activeLinks.Count > int.MaxValue)
            return Fail(400, "questions", "Order index is too large.");

        var now = DateTime.UtcNow;

        foreach (var link in activeLinks)
        {
            if (!requestedQuestionIds.Contains(link.QuestionId))
            {
                link.IsDeleted = true;
                link.DeletedAt = now;
            }
            else
            {
                link.OrderIndex = temporaryIndex++;
            }

            link.UpdatedAt = now;
        }

        await unitOfWork.SaveChangesAsync();

        var existingLinks = links.ToDictionary(link => link.QuestionId);
        var newLinks = new List<QuizQuestion>();

        foreach (var question in request.Questions)
        {
            if (existingLinks.TryGetValue(question.QuestionId, out var existingLink))
            {
                existingLink.IsDeleted = false;
                existingLink.DeletedAt = null;
                existingLink.OrderIndex = question.OrderIndex;
                existingLink.UpdatedAt = now;
            }
            else
            {
                newLinks.Add(new QuizQuestion
                {
                    QuizId = request.QuizId,
                    QuestionId = question.QuestionId,
                    OrderIndex = question.OrderIndex,
                    CreatedAt = now,
                    UpdatedAt = now,
                    IsDeleted = false
                });
            }
        }

        if (newLinks.Count > 0)
            await quizQuestionRepository.AddQuizQuestionLinksAsync(newLinks, cancellationToken);

        await unitOfWork.SaveChangesAsync();

        await transaction.CommitAsync(cancellationToken);

        return RequestResponse.OK();
    }

    private static RequestResponse Fail(int statusCode, string field, string message) =>
        RequestResponse.Fail(statusCode, new Dictionary<string, string[]> { [field] = [message] });
}