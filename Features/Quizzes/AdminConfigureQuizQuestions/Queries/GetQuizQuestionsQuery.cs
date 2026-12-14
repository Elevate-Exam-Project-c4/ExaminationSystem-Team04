using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;

public record GetQuizQuestionsQuery(Guid QuizId)
    : IRequest<RequestResponse<List<ConfigureQuizQuestionDto>>>;