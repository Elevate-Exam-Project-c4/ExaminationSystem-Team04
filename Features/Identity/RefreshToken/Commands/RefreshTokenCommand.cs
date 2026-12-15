using exam_system.Features.Identity.RefreshToken.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands
{
    public record RefreshTokenCommand(string RefreshToken) : IRequest<RequestResponse<RefreshTokenResult>>;
}
