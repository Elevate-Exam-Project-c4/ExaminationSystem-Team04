using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;

public record ConfigureQuizQuestionsWorkflowRequest(
    Guid QuizId,
    List<ConfigureQuizQuestionDto> Questions
) : IRequest<RequestResponse<ConfigureQuizQuestionsResponseDto>>;