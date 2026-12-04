using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers
{
    public class ConfigureQuizQuestionsCommandHandler
        : IRequestHandler<
            ConfigureQuizQuestionsCommand,
            RequestResponse<ConfigureQuizQuestionsResponseDto>>
    {
        private readonly ConfigureQuizQuestionsOrchestrator _orchestrator;

        public ConfigureQuizQuestionsCommandHandler(
            ConfigureQuizQuestionsOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<RequestResponse<ConfigureQuizQuestionsResponseDto>>
            Handle(
                ConfigureQuizQuestionsCommand request,
                CancellationToken cancellationToken)
        {
            return await _orchestrator.ExecuteAsync(
                request.QuizId,
                request.Questions,
                cancellationToken);
        }
    }
}