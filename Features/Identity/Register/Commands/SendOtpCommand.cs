using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Register.Commands
{
    public record SendOtpCommand(Guid UserId, string Email):IRequest<RequestResponse<SendOtpResult>>;
    
}
