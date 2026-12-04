using exam_system.Features.Quizzes.AdminManageQuestions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Queries
{
    public record GetQuestionsQuery(string? SearchTerm,int PageIndex = 1,int PageSize = 10) : IRequest<RequestResponse<PaginatedResult<QuestionListDto>>>;
    
}
