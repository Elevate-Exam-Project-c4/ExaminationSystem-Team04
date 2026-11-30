using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Register.Handlers
{
    public class RegisterOrchestratorCommandHandler : IRequestHandler<RegisterOrchestratorCommand, RequestResponse<RegisteredUserResult>>
    {
        private readonly IMediator _mediator;

        public RegisterOrchestratorCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<RegisteredUserResult>> Handle(RegisterOrchestratorCommand request, CancellationToken cancellationToken)
        {
            // 1. Create User
            var registerCommand = new RegisterCommand(
                request.FullName,
                request.Email,
                request.Password
            );

            var registerResponce = await _mediator.Send(
                registerCommand,
                cancellationToken
            );

            if (!registerResponce.Success)
            {
                return RequestResponse<RegisteredUserResult>.Fail(registerResponce.StatusCode, registerResponce.Errors);
            }           

            var RegisteredUser = registerResponce.Data;

            // Step2: Send Otp
            var OtpResponce = await _mediator.Send(new SendOtpCommand(RegisteredUser!.UserId, RegisteredUser.Email) , cancellationToken);

            // Step 3: Prepare final registration response

            var emailSent = OtpResponce.Success && OtpResponce.Data?.EmailSent == true;
            var result = new RegisteredUserResult(
                RegisteredUser.UserId,
                RegisteredUser.Email,
                emailSent);

            return RequestResponse<RegisteredUserResult>.OK(result , 201);
        }
    }
}
