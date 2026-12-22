using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record ValidatePasswordResetOtpCommand(Guid UserId, string Email, string Otp) : IRequest<RequestResponse<bool>>;
}
