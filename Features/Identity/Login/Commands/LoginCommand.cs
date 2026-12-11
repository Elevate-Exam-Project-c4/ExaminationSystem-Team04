using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Commands
{
    public class LoginCommand : IRequest<RequestResponse<LoginResponseDto>>
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
