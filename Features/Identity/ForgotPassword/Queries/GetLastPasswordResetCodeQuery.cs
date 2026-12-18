using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Queries
{
    public record GetLastPasswordResetCodeQuery(Guid UserId) : IRequest<RequestResponse<DateTime?>>;

}
