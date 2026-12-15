using exam_system.Features.Identity.ForgotPassword.Dtos;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record ValidatePasswordResetTokenCommand(string Token) : IRequest<RequestResponse<ValidatedPasswordResetTokenResult>>;
}
