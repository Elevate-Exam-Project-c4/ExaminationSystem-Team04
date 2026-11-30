using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
     public record class UpdateOptionCommand(Guid id, string newText) : IRequest<RequestResponse<bool>>;
    
}
