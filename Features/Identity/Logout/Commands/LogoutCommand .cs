using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Logout.Commands
{
    public record LogoutCommand(string refreshToken) : IRequest<RequestResponse<bool>>;
}
