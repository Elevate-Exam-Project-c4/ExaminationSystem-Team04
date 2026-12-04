
using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators
{
    public class ConfigureQuizQuestionsOrchestrator
    {
        private readonly IQuizQuestionRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ConfigureQuizQuestionsOrchestrator(
            IQuizQuestionRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<ConfigureQuizQuestionsResponseDto>>
            ExecuteAsync(
                Guid quizId,
                List<ConfigureQuizQuestionDto> questions,
                CancellationToken cancellationToken)
        {
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Get Quiz and acquire a lock.
                var quiz = await _repository.GetQuizForUpdateAsync(
                    quizId,
                    cancellationToken);

                if (quiz is null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<ConfigureQuizQuestionsResponseDto>
                        .Fail(404);
                }

                // 2. Only Draft quizzes can be modified.
                if (quiz.Status != QuizStatus.draft)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<ConfigureQuizQuestionsResponseDto>
                        .Fail(409);
                }

                // 3. Check whether the quiz has previous attempts.
                var hasAttempts = await _repository.HasAnyAttemptsAsync(
                    quizId,
                    cancellationToken);

                if (hasAttempts)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<ConfigureQuizQuestionsResponseDto>
                        .Fail(409);
                }

                // 4. Validate that all requested questions are active.
                var questionIds = questions
                    .Select(x => x.QuestionId)
                    .ToList();

                var activeQuestions =
                    await _repository.GetActiveQuestionsByIdsAsync(
                        questionIds,
                        cancellationToken);

                if (activeQuestions.Count != questionIds.Count)
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    return RequestResponse<ConfigureQuizQuestionsResponseDto>
                        .Fail(400);
                }

                // 5. Get ALL existing assignments,
                // including soft-deleted assignments.
                var existingLinks =
                    await _repository.GetAllQuizQuestionsAsync(
                        quizId,
                        cancellationToken);

                var now = DateTime.UtcNow;

                // 6. Soft-delete currently active assignments.
                var linksToDelete = existingLinks
                    .Where(x => !x.IsDeleted)
                    .ToList();

                foreach (var link in linksToDelete)
                {
                    link.IsDeleted = true;
                    link.DeletedAt = now;
                    link.UpdatedAt = now;
                }

                if (linksToDelete.Count > 0)
                {
                    _repository.UpdateQuizQuestions(linksToDelete);
                }

                // Save first to release the active unique OrderIndex index.
                await _unitOfWork.SaveChangesAsync();

                // 7. Build a lookup for existing assignments.
                var existingLinksByQuestionId = existingLinks
                    .ToDictionary(x => x.QuestionId);

                var linksToReactivate = new List<QuizQuestion>();
                var newLinks = new List<QuizQuestion>();

                foreach (var question in questions)
                {
                    if (existingLinksByQuestionId.TryGetValue(
                        question.QuestionId,
                        out var existingLink))
                    {
                        // Reuse the existing database row.
                        existingLink.IsDeleted = false;
                        existingLink.DeletedAt = null;
                        existingLink.OrderIndex = question.OrderIndex;
                        existingLink.UpdatedAt = now;

                        linksToReactivate.Add(existingLink);
                    }
                    else
                    {
                        // Create a new assignment.
                        newLinks.Add(new QuizQuestion
                        {
                            QuizId = quizId,
                            QuestionId = question.QuestionId,
                            OrderIndex = question.OrderIndex,
                            CreatedAt = now,
                            UpdatedAt = now,
                            IsDeleted = false,
                            DeletedAt = null
                        });
                    }
                }

                // 8. Save reactivated and new assignments.
                if (linksToReactivate.Count > 0)
                {
                    _repository.UpdateQuizQuestions(linksToReactivate);
                }

                if (newLinks.Count > 0)
                {
                    _repository.AddQuizQuestions(newLinks);
                }

                await _unitOfWork.SaveChangesAsync();

                // 9. Retrieve updated assignments with question details.
                var updatedLinks =
                    await _repository.GetActiveQuizQuestionsWithDetailsAsync(
                        quizId,
                        cancellationToken);

                // 10. Calculate publication readiness.
                var isReady = IsReadyForPublication(updatedLinks);

                // 11. Prepare response.
                var response = new ConfigureQuizQuestionsResponseDto
                {
                    QuizId = quizId,

                    Questions = updatedLinks
                        .Select(x => new ConfigureQuizQuestionDto
                        {
                            QuestionId = x.QuestionId,
                            OrderIndex = x.OrderIndex
                        })
                        .ToList(),

                    IsReadyForPublication = isReady
                };

                // 12. Commit all changes.
                await transaction.CommitAsync(cancellationToken);

                return RequestResponse<ConfigureQuizQuestionsResponseDto>
                    .OK(response);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        private static bool IsReadyForPublication(
            List<QuizQuestion> quizQuestions)
        {
            if (quizQuestions.Count == 0)
                return false;

            return quizQuestions.All(x =>
                x.Question != null &&
                !x.Question.IsDeleted &&
                x.Question.QuestionOptions != null &&
                x.Question.QuestionOptions.Count >= 2 &&
                x.Question.QuestionOptions.Count(
                    option => option.IsCorrect) == 1);
        }
    }
}
