using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands
{
    public record ConfigureQuizQuestionsCommand(
        Guid QuizId,
        List<ConfigureQuizQuestionDto> Questions
    ) : IRequest<RequestResponse<ConfigureQuizQuestionsResponseDto>>;
}

