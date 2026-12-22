using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Identity.ForgotPassword.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.ForgotPassword.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [EnableRateLimiting("auth")]
    public class ForgotPasswordController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ForgotPasswordController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword( [FromBody] ForgotPasswordViewModel model,CancellationToken cancellationToken)
        {
            var command = new ForgotPasswordCommand(model.Email);

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<bool>.Fail(
                    response.StatusCode,
                    "Failed to process password reset request.",
                    response.Errors
                );

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var successResponse = EndpointResponse<bool>.OK(
                response.Data,
                response.StatusCode,
                "If the email is registered, password reset instructions will be sent."
            );

            return Ok(successResponse);
        }

        [HttpPost("resend-password-reset-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendPasswordResetOtp([FromBody] ForgotPasswordViewModel model,CancellationToken cancellationToken)
        {
            var command = new ForgotPasswordCommand(model.Email);

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<bool>.Fail(
                    response.StatusCode,
                    "Failed to process password reset request.",
                    response.Errors
                );

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var successResponse = EndpointResponse<bool>.OK(
                response.Data,
                response.StatusCode,
                "If the email is registered, password reset instructions will be sent."
            );

            return Ok(successResponse);
        }

        [HttpPost("verify-password-reset-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyPasswordResetOtp([FromBody] VerifyPasswordResetOtpViewModel model,CancellationToken cancellationToken)
        {
            var command = new VerifyPasswordResetOtpCommand(
                model.Email,
                model.Otp
            );

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<string>.Fail(
                    response.StatusCode,
                    "Password reset verification failed.",
                    response.Errors
                );

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var successResponse = EndpointResponse<string>.OK(
                response.Data!,
                response.StatusCode,
                "Password reset verification successful."
            );

            return StatusCode(successResponse.StatusCode, successResponse);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordViewModel model,CancellationToken cancellationToken)
        {
            var command = new ResetPasswordCommand(
                model.Token,
                model.NewPassword,
                model.ConfirmPassword
            );

            var response = await _mediator.Send(command, cancellationToken);

            if (!response.Success)
            {
                var errorResponse = EndpointResponse<bool>.Fail(
                    response.StatusCode,
                    "Password reset failed.",
                    response.Errors
                );

                return StatusCode(errorResponse.StatusCode, errorResponse);
            }

            var successResponse = EndpointResponse<bool>.OK(
                response.Data,
                response.StatusCode,
                "Password reset successful."
            );

            return StatusCode(successResponse.StatusCode, successResponse);
        }
    }
}
