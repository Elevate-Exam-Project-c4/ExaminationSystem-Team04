using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record ResetPasswordCommand(string Token,string NewPassword,string ConfirmPassword) : IRequest<RequestResponse<bool>>;
}
