using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Queries
{
    // put search for searching that was in user story
    public record GetOptionsQuery(string?Search, int pageIndex = 1 , int pageSize = 10) : IRequest<RequestResponse<PaginatedResult<GetOptionsDTO>>>;
    
    
}
