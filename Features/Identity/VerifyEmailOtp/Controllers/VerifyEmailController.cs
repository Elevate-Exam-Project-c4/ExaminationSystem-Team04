using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using exam_system.Features.Identity.VerifyEmailOtp.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.VerifyEmailOtp.Controllers
{
    [ApiController]
    [Route("api/auth/[controller]")]
    public class VerifyEmailController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VerifyEmailController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailViewModel model, CancellationToken cancellationToken)
        {
            var command = new VerifyOtpCommand(
                model.Email?.Trim() ?? string.Empty,
                model.Otp?.Trim() ?? string.Empty
            );

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<bool>.Fail(
                    response.StatusCode,
                    "Email verification failed.",
                    response.Errors
                );

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var successResponse = EndpointResponse<bool>.OK(
                response.Data,
                response.StatusCode,
                "Email verified successfully."
            );

            return StatusCode(successResponse.StatusCode, successResponse);
        }
    }
}
