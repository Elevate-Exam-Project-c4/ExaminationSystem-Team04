using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record InvalidatePasswordResetTokensCommand(Guid UserId) : IRequest<RequestResponse<bool>>;
}
