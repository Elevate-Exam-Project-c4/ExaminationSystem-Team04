using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record CreatePasswordResetTokenCommand(Guid UserId , string TokenHash , DateTime ExpiresAt) : IRequest<RequestResponse<bool>>;
}
