using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Queries
{
    public record GetQuestionByIdQuery(Guid Id) : IRequest<RequestResponse<QuestionDetailsDto>>
    {
    }
}
