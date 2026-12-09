using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Queries
{
    public record GetOptionByIdQuery(Guid id) : IRequest<RequestResponse<GetByIdOptionDTO>>;



}
