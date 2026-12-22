using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;

public sealed record GetQuizDetailQuery(Guid DiplomaId, Guid QuizId)
    : IRequest<RequestResponse<QuizSettingsDto>>;
